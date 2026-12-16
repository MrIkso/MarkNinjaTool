using MarkNinjaTool;
using System.Text;

namespace MarkNinjaConverter;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        if (args.Length == 0)
        {
            ShowHelp();
            return;
        }

        string command = args[0].ToLowerInvariant();

        try
        {
            switch (command)
            {
                case "decode-str":
                    if (args.Length < 3)
                        throw new ArgumentException("Not enough arguments for decode-str");
                    DecodeStr(args[1], args[2]);
                    break;

                case "encode-str":
                    if (args.Length < 3)
                        throw new ArgumentException("Not enough arguments for encode-str");
                    EncodeStr(args[1], args[2]);
                    break;

                case "decode-tex":
                case "tex2dds":
                    if (args.Length < 2)
                        throw new ArgumentException("Please specify an input .tex file");
                    DecodeSingleTex(args[1], args.Length >= 3 ? args[2] : null);
                    break;

                case "encode-tex":
                case "dds2tex":
                    if (args.Length < 2)
                        throw new ArgumentException("Please specify an input .dds file");
                    EncodeSingleDds(args[1], args.Length >= 3 ? args[2] : null);
                    break;

                case "tex-folder":
                    if (args.Length < 2)
                        throw new ArgumentException("Folder not specified for tex-folder");
                    ConvertTexFolder(args[1]);
                    break;

                case "dds-folder":
                    if (args.Length < 2)
                        throw new ArgumentException("Folder not specified for dds-folder");
                    ConvertDdsFolder(args[1]);
                    break;

                default:
                    Console.WriteLine($"Unknown command: {command}");
                    ShowHelp();
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[Error]: {ex.Message}");
            ShowHelp();
        }
    }

    static void ShowHelp()
    {
        Console.WriteLine("\n===================== Usage =====================");
        Console.WriteLine("Text operations (STR):");
        Console.WriteLine("  decode-str <input.str> <output.txt>    – decode .str to text");
        Console.WriteLine("  encode-str <input.csv> <output.str>    – encode CSV to .str");
        Console.WriteLine();
        Console.WriteLine("Single texture conversion:");
        Console.WriteLine("  decode-tex <file.tex> [output.dds]     – convert .tex -> .dds");
        Console.WriteLine("  encode-tex <file.dds> [output.tex]     – convert .dds -> .tex");
        Console.WriteLine();
        Console.WriteLine("Batch texture conversion in folder:");
        Console.WriteLine("  tex-folder <folder_path>               – convert all .tex -> .dds");
        Console.WriteLine("  dds-folder <folder_path>               – convert all .dds -> .tex");
        Console.WriteLine();
        Console.WriteLine("Examples:");
        Console.WriteLine("  MarkNinjaTool.exe encode-tex \"ui.dds\"");
        Console.WriteLine("  MarkNinjaTool.exe dds-folder \"D:\\Modding\\fonts\"");
        Console.WriteLine("=================================================\n");
    }

    #region STR Methods

    static void DecodeStr(string input, string output)
    {
        IParser parser = new SRTParser();
        parser.Decode(input, output);
        Console.WriteLine($".str decoded: {input} -> {output}");
    }

    static void EncodeStr(string input, string output)
    {
        IParser parser = new SRTParser();
        parser.Encode(input, output);
        Console.WriteLine($".str encoded: {input} -> {output}");
    }

    #endregion

    #region Single Texture Methods

    static void DecodeSingleTex(string inputTex, string? outputDds)
    {
        if (!File.Exists(inputTex))
            throw new FileNotFoundException($"File not found: {inputTex}");

        outputDds ??= Path.ChangeExtension(inputTex, ".dds");

        IParser texParser = new KTexParser();
        texParser.Decode(inputTex, outputDds);
        Console.WriteLine($"Success: {inputTex} -> {outputDds}");
    }

    static void EncodeSingleDds(string inputDds, string? outputTex)
    {
        if (!File.Exists(inputDds))
            throw new FileNotFoundException($"File not found: {inputDds}");

        outputTex ??= Path.ChangeExtension(inputDds, ".tex");

        IParser texParser = new KTexParser();
        texParser.Encode(inputDds, outputTex);
        Console.WriteLine($"Success: {inputDds} -> {outputTex}");
    }

    #endregion

    #region Batch Texture Methods

    static void ConvertTexFolder(string folder)
    {
        if (!Directory.Exists(folder))
            throw new DirectoryNotFoundException($"Directory not found: {folder}");

        string[] texFiles = Directory.GetFiles(folder, "*.tex");
        if (texFiles.Length == 0)
        {
            Console.WriteLine("No .tex files found in the folder.");
            return;
        }

        IParser texParser = new KTexParser();
        int count = 0;
        foreach (string texFile in texFiles)
        {
            string ddsFile = Path.ChangeExtension(texFile, ".dds");
            Console.WriteLine($"[{++count}/{texFiles.Length}] {Path.GetFileName(texFile)} -> {Path.GetFileName(ddsFile)}");
            texParser.Decode(texFile, ddsFile);
        }
        Console.WriteLine($"Done! Processed {texFiles.Length} files (.tex -> .dds).");
    }

    static void ConvertDdsFolder(string folder)
    {
        if (!Directory.Exists(folder))
            throw new DirectoryNotFoundException($"Directory not found: {folder}");

        string[] ddsFiles = Directory.GetFiles(folder, "*.dds");
        if (ddsFiles.Length == 0)
        {
            Console.WriteLine("No .dds files found in the folder.");
            return;
        }

        IParser texParser = new KTexParser();
        int count = 0;
        foreach (string ddsFile in ddsFiles)
        {
            string texFile = Path.ChangeExtension(ddsFile, ".tex");
            Console.WriteLine($"[{++count}/{ddsFiles.Length}] {Path.GetFileName(ddsFile)} -> {Path.GetFileName(texFile)}");
            texParser.Encode(ddsFile, texFile);
        }
        Console.WriteLine($"Done! Processed {ddsFiles.Length} files (.dds -> .tex).");
    }

    #endregion
}