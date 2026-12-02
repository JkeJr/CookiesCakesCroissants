using System.Text.Json;
using System.Text.Json.Serialization;
using OliveBranchBakes.Models;

namespace OliveBranchBakes.Services
{
    public class DataStore
    {
        private readonly string _dataDirectory;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public DataStore(string? dataDirectory = null)
        {
            _dataDirectory = dataDirectory ??
                Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "OliveBranchBakes");

            Directory.CreateDirectory(_dataDirectory);
        }

        public void Save<T>(string fileName, T data)
        {
            string path = GetPath(fileName);

            string json = JsonSerializer.Serialize(data, _jsonOptions);

            File.WriteAllText(path, json);
        }

        public T? Load<T>(string fileName)
        {
            string path = GetPath(fileName);

            if (!File.Exists(path))
            {
                return default;
            }

            string json = File.ReadAllText(path);

            return JsonSerializer.Deserialize<T>(json, _jsonOptions);
        }

        private string GetPath(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName) ||
                fileName != Path.GetFileName(fileName) ||
                !fileName.EndsWith(
                    ".json", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "Use a simple JSON filename, such as products.json.",
                    nameof(fileName));
            }

            return Path.Combine(_dataDirectory, fileName);
        }
    }
}