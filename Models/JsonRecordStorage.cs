using System.IO;
using System.Text.Json;

namespace Game2048.Models;

public class JsonRecordStorage : IRecordStorage
{
    private readonly string _filePath;

    public JsonRecordStorage(string fileName = "record.json")
    {
        _filePath = Path.Combine(AppContext.BaseDirectory, fileName);
    }

    public int LoadBestScore()
    {
        if (!File.Exists(_filePath))
        {
            return 0;
        }

        try
        {
            string json = File.ReadAllText(_filePath);
            RecordData? data = JsonSerializer.Deserialize<RecordData>(json);
            if (data == null || data.BestScore < 0)
            {
                return 0;
            }

            return data.BestScore;
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return 0;
        }
    }

    public void SaveBestScore(int score)
    {
        if (score < 0)
        {
            score = 0;
        }

        try
        {
            RecordData data = new RecordData { BestScore = score };
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }

    private class RecordData
    {
        public int BestScore { get; set; }
    }
}
