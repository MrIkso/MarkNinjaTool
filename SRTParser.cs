using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using System.Text;

namespace MarkNinjaTool;

internal class SRTParser : IParser
{

    class STREntry
    {
        public Guid Id { get; set; }
        public string Text { get; set; }
    }

    public void Decode(string inputFilePath, string outputFilePath)
    {
        using BinaryReader reader = new BinaryReader(File.Open(inputFilePath, FileMode.Open));

        // читаємо заголовок файлу

        char[] magic = reader.ReadChars(4);
        uint version = reader.ReadUInt32();
        uint language = reader.ReadUInt32();
        uint entryCount = reader.ReadUInt32();
        
        // читаємо записи
        List<STREntry> entries = new List<STREntry>();

        for (int i = 0; i < entryCount; i++)
        {
            Guid id = new Guid(reader.ReadBytes(16));
            // в c# Read7BitEncodedInt читає наш LEB128
            int textLength = reader.Read7BitEncodedInt();
            string text = Encoding.Unicode.GetString(reader.ReadBytes(textLength));

            entries.Add(new STREntry { Id = id, Text = text });
        }

        WriteToCSVFile(outputFilePath, entries);
    }

    public void Encode(string inputFilePath, string outputFilePath)
    {
        List<STREntry> entries = ReadFromCSVFile(inputFilePath);
        using (BinaryWriter writer = new BinaryWriter(File.Open(outputFilePath, FileMode.Create)))
        {
            // записуємо заголовок файлу
            writer.Write("STRT".ToArray<char>());
            writer.Write((uint)1); // версія
            writer.Write(0); // мова
            writer.Write((uint)entries.Count); // кількість записів

            // записуємо записи
            foreach (STREntry entry in entries)
            {
                writer.Write(entry.Id.ToByteArray());
                byte[] textBytes = Encoding.Unicode.GetBytes(entry.Text);
                writer.Write7BitEncodedInt(textBytes.Length);
                writer.Write(textBytes);
            }
        }
    }


    private void WriteToCSVFile(string outputFilePath, List<STREntry> entries)
    {
        var csvOptions = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            Encoding = Encoding.UTF8,
            ShouldQuote = args => true

        };
        using (var writer = new StreamWriter(outputFilePath, false, Encoding.UTF8))
        using (var csv = new CsvWriter(writer, csvOptions))
        {
            csv.WriteHeader<STREntry>();
            csv.NextRecord();
            foreach (var entry in entries)
            {
                csv.WriteRecord(entry);
                csv.NextRecord();
            }
        }

    }


    private List<STREntry> ReadFromCSVFile(string inputFilePath)
    {
        var csvOptions = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            Encoding = Encoding.UTF8,
            ShouldQuote = args => true
        };
        using (var reader = new StreamReader(inputFilePath, Encoding.UTF8))
        using (var csv = new CsvReader(reader, csvOptions))
        {
            var records = csv.GetRecords<STREntry>();
            return records.ToList();
        }
    }
}
