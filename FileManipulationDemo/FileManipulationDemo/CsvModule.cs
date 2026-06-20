using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

public static class CsvModule
{
    public static async Task<List<string[]>> ReadAllCsvAsync(string filePath, Encoding encoding)
    {
        var records = new List<string[]>();
        if (!File.Exists(filePath)) return records;

        var lines = await File.ReadAllLinesAsync(filePath, encoding);
        foreach (var line in lines)
        {
            var columns = line.Split(',');
            records.Add(columns);
        }
        return records;
    }

    public static async Task ReadLineByLineAsync(string filePath, Encoding encoding, Action<string[]> processLine)
    {
        using var reader = new StreamReader(filePath, encoding);
        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
            if (line != null)
                processLine(line.Split(','));
        }
    }

    public static async Task WriteAllCsvAsync(string filePath, List<string[]> data, Encoding encoding)
    {
        using var writer = new StreamWriter(filePath, false, encoding);
        foreach (var row in data)
        {
            await writer.WriteLineAsync(string.Join(",", row));
        }
    }

    public static async Task AppendCsvAsync(string filePath, string[] row, Encoding encoding)
    {
        using var writer = new StreamWriter(filePath, true, encoding);
        await writer.WriteLineAsync(string.Join(",", row));
    }
}
