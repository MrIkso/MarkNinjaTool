using BCnEncoder.Shared;
using BCnEncoder.Shared.ImageFiles;

namespace MarkNinjaTool;

public class KTexParser : IParser
{
    public enum KtexFormat : byte
    {
        BC1_UNORM = 0,  // DXT1
        BC2_UNORM = 1,  // DXT3
        BC3_UNORM = 2,  // DXT5
        B8G8R8X8_UNORM = 3,  // 32-бітний RGB
        B8G8R8A8_UNORM = 4,  // 32-бітний RGBA
        R32G32B32_UINT = 5,  // R32G32B32
        R16_UNORM = 6,  // 16-бітний одноканальний
        R8_UNORM = 7,  // 8-бітний одноканальний
        BC7_UNORM = 9   // BC7
    };

    public class KTexMipMap
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public int Pitch { get; set; }

        public byte[] Data { get; set; }
    }

    public void Decode(string inputFilePath, string outputFilePath)
    {
        using (var reader = new BinaryReader(File.Open(inputFilePath, FileMode.Open)))
        {
            char[] magic = reader.ReadChars(4); // "KTEX"
            byte unk1 = reader.ReadByte(); // 0xFF
            byte unk2 = reader.ReadByte(); // 0x00
            byte mipCount = reader.ReadByte();
            KtexFormat format = (KtexFormat)reader.ReadByte();

            List<KTexMipMap> mipMaps = new List<KTexMipMap>();
            for (int i = 0; i < mipCount; i++)
            {
                KTexMipMap mipMap = new KTexMipMap();
                mipMap.Width = reader.ReadUInt16();
                mipMap.Height = reader.ReadUInt16();
                mipMap.Pitch = reader.ReadUInt16();
                mipMap.Data = reader.ReadBytes(reader.ReadInt32());
                mipMaps.Add(mipMap);
            }

            reader.Close();

            // Save the first mipmap to DDS
            SaveToDDS(format, mipMaps[0], outputFilePath);
        }
    }

    private void SaveToDDS(KtexFormat format, KTexMipMap data, string outputPath)
    {
        var compressionFormat = GetCompressionFormat(format);
        DdsFile ddsFile;
        if (compressionFormat.IsCompressedFormat())
        {
            var (header, dx10header) = DdsHeader.InitializeCompressed(data.Width, data.Height, GetCompressionFormat(format), true);
            ddsFile = new DdsFile(header, dx10header);
        }
        else
        {
            var header = DdsHeader.InitializeUncompressed(data.Width, data.Height, GetCompressionFormat(format));
            ddsFile = new DdsFile(header);
        }

        var face = new DdsFace((uint)data.Width, (uint)data.Height, (uint)data.Data.Length, 1);
        var surface = new DdsMipMap(data.Data, (uint)data.Width, (uint)data.Height);

        face.MipMaps[0] = surface;
        ddsFile.Faces.Add(face);
        ddsFile.Write(File.Create(outputPath));

    }

    private DxgiFormat GetCompressionFormat(KtexFormat format)
    {
        return format switch
        {
            KtexFormat.BC1_UNORM => DxgiFormat.DxgiFormatBc1Unorm,
            KtexFormat.BC2_UNORM => DxgiFormat.DxgiFormatBc2Unorm,
            KtexFormat.BC3_UNORM => DxgiFormat.DxgiFormatBc3Unorm,
            KtexFormat.B8G8R8A8_UNORM => DxgiFormat.DxgiFormatB8G8R8A8Unorm,
            KtexFormat.B8G8R8X8_UNORM => DxgiFormat.DxgiFormatB8G8R8X8Unorm,
            KtexFormat.R32G32B32_UINT => DxgiFormat.DxgiFormatR32G32B32Uint,
            KtexFormat.R16_UNORM => DxgiFormat.DxgiFormatR16Unorm,
            KtexFormat.R8_UNORM => DxgiFormat.DxgiFormatR8Unorm,
            KtexFormat.BC7_UNORM => DxgiFormat.DxgiFormatBc7Unorm,
            _ => throw new ArgumentOutOfRangeException(nameof(format), $"Unsupported format: {format}"),
        };
    }

    public void Encode(string inputFilePath, string outputFilePath)
    {
        DdsFile ddsFile = DdsFile.Load(File.Open(inputFilePath, FileMode.Open));
        var dx10Format = ddsFile.header.ddsPixelFormat.IsDxt10Format;
        KtexFormat ktexFormat;
        if (dx10Format)
        {
            ktexFormat = GetKtexFormat(ddsFile.dx10Header.dxgiFormat);
        }
        else
        {
            ktexFormat = GetKtexFormat(ddsFile.header.ddsPixelFormat.DxgiFormat);
        }   

        int width = (int)ddsFile.Faces[0].MipMaps[0].Width;
        int height = (int)ddsFile.Faces[0].MipMaps[0].Height;

        int pitch = CalculatePitch(ktexFormat, width);

        KTexMipMap kTex = new KTexMipMap
        {
            Width = width,
            Height = height,
            Pitch = pitch,
            Data = ddsFile.Faces[0].MipMaps[0].Data
        };

        using (var writer = new BinaryWriter(File.Open(outputFilePath, FileMode.Create)))
        {
            writer.Write("KTEX".ToCharArray());
            writer.Write((byte)0xFF);
            writer.Write((byte)0x00);
            writer.Write((byte)1); // mipCount
            writer.Write((byte)ktexFormat);
            writer.Write((ushort)kTex.Width);
            writer.Write((ushort)kTex.Height);
            writer.Write((ushort)kTex.Pitch);
            writer.Write(kTex.Data.Length);
            writer.Write(kTex.Data);
            writer.Close();
        }

    }

    private KtexFormat GetKtexFormat(DxgiFormat format)
    {
        return format switch
        {
            DxgiFormat.DxgiFormatBc1Unorm => KtexFormat.BC1_UNORM,
            DxgiFormat.DxgiFormatBc2Unorm => KtexFormat.BC2_UNORM,
            DxgiFormat.DxgiFormatBc3Unorm => KtexFormat.BC3_UNORM,
            DxgiFormat.DxgiFormatB8G8R8A8Unorm => KtexFormat.B8G8R8A8_UNORM,
            DxgiFormat.DxgiFormatB8G8R8X8Unorm => KtexFormat.B8G8R8X8_UNORM,
            DxgiFormat.DxgiFormatR32G32B32Uint => KtexFormat.R32G32B32_UINT,
            DxgiFormat.DxgiFormatR16Unorm => KtexFormat.R16_UNORM,
            DxgiFormat.DxgiFormatR8Unorm => KtexFormat.R8_UNORM,
            DxgiFormat.DxgiFormatBc7Unorm => KtexFormat.BC7_UNORM,
            _ => throw new ArgumentOutOfRangeException(nameof(format), $"Unsupported format: {format}"),
        };
    }

    private int CalculatePitch(KtexFormat format, int width)
    {
        switch (format)
        {
            case KtexFormat.BC1_UNORM:
                return Math.Max(1, (width + 3) / 4) * 8; // 8 байт на блок 4x4

            case KtexFormat.BC2_UNORM:
            case KtexFormat.BC3_UNORM:
            case KtexFormat.BC7_UNORM:
                return Math.Max(1, (width + 3) / 4) * 16; // 16 байт на блок 4x4

            case KtexFormat.R8_UNORM:
                return width * 1; // 1 байт на піксель

            case KtexFormat.R16_UNORM:
                return width * 2; // 2 байти на піксель

            case KtexFormat.B8G8R8X8_UNORM:
            case KtexFormat.B8G8R8A8_UNORM:
                return width * 4; // 4 байти на піксель (BGRA32)

            case KtexFormat.R32G32B32_UINT:
                return width * 12; // 12 байтів на піксель (R32G32B32)

            default:
                throw new ArgumentOutOfRangeException(nameof(format), $"Unsupported format: {format}");
        }
    }
}
