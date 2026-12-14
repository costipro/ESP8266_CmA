using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ESP8266_CmA
{
    public sealed class JsonSettingsStore
    {
        private readonly JsonSerializerOptions _serializerOptions = new()
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        public JsonSettingsStore(string applicationFolderName)
        {
            StorageDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                applicationFolderName);

            _serializerOptions.Converters.Add(new JsonStringEnumConverter());
        }

        public string StorageDirectory { get; }

        public string GetFilePath(string fileName)
        {
            return Path.Combine(StorageDirectory, fileName);
        }

        public bool TryLoad<T>(string fileName, out T? value) where T : class
        {
            string filePath = GetFilePath(fileName);
            value = null;

            if (!File.Exists(filePath))
            {
                return false;
            }

            try
            {
                using FileStream stream = File.OpenRead(filePath);
                value = JsonSerializer.Deserialize<T>(stream, _serializerOptions);
                return value is not null;
            }
            catch
            {
                return false;
            }
        }

        public void Save<T>(string fileName, T value)
        {
            Directory.CreateDirectory(StorageDirectory);

            using FileStream stream = File.Create(GetFilePath(fileName));
            JsonSerializer.Serialize(stream, value, _serializerOptions);
        }
    }
}
