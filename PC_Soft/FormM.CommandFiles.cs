using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace ESP8266_CmA
{
    public partial class FormM
    {
        private void BtnImportCommands_Click(object? sender, EventArgs e)
        {
            string initialDirectory = ResolveDialogDirectory(_lastCommandImportPath, _settingsStore.StorageDirectory);

            using OpenFileDialog dialog = new()
            {
                Filter = "JSON or text (*.json;*.txt)|*.json;*.txt|JSON files (*.json)|*.json|Text files (*.txt)|*.txt|All files (*.*)|*.*",
                Title = "Import AT commands",
                InitialDirectory = initialDirectory,
                FileName = AtCommandsFileName
            };

            if (File.Exists(_lastCommandImportPath))
            {
                dialog.FileName = _lastCommandImportPath;
            }

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                ApplyImportedCommands(LoadCommandsFromFile(dialog.FileName));
                RememberLastPath(ref _lastCommandImportPath, dialog.FileName);
                toolStatusMode.Text = $"Commands imported from {Path.GetFileName(dialog.FileName)}.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Import failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                toolStatusMode.Text = "Import failed.";
            }
        }

        private void BtnExportCommands_Click(object? sender, EventArgs e)
        {
            string initialDirectory = ResolveDialogDirectory(_lastCommandExportPath, _settingsStore.StorageDirectory);

            using SaveFileDialog dialog = new()
            {
                Filter = "JSON files (*.json)|*.json|Text files (*.txt)|*.txt|All files (*.*)|*.*",
                Title = "Export AT commands",
                InitialDirectory = initialDirectory,
                FileName = string.IsNullOrWhiteSpace(_lastCommandExportPath) ? AtCommandsFileName : Path.GetFileName(_lastCommandExportPath)
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                SaveCommandsToFile(dialog.FileName);
                RememberLastPath(ref _lastCommandExportPath, dialog.FileName);
                toolStatusMode.Text = $"Commands exported to {Path.GetFileName(dialog.FileName)}.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                toolStatusMode.Text = "Export failed.";
            }
        }

        private void ApplyImportedCommands(AtCommandsModel model)
        {
            int limit = Math.Min(_commandLines.Count, model.Commands.Count);

            for (int i = 0; i < limit; i++)
            {
                _commandLines[i].CommandText = model.Commands[i];
            }

            for (int i = limit; i < _commandLines.Count; i++)
            {
                _commandLines[i].CommandText = string.Empty;
            }

            ApplyAtCommandLineTransmissionSettings(model);
        }

        private AtCommandsModel LoadCommandsFromFile(string filePath)
        {
            string extension = Path.GetExtension(filePath);

            if (extension.Equals(".txt", StringComparison.OrdinalIgnoreCase))
            {
                return new AtCommandsModel
                {
                    Commands = File.ReadAllLines(filePath, Encoding.UTF8).ToList()
                };
            }

            string json = File.ReadAllText(filePath, Encoding.UTF8);

            AtCommandsModel? model = JsonSerializer.Deserialize<AtCommandsModel>(json, CreateJsonSerializerOptions());
            if (model?.Commands is not null)
            {
                return model;
            }

            List<string>? list = JsonSerializer.Deserialize<List<string>>(json, CreateJsonSerializerOptions());
            if (list is not null)
            {
                return new AtCommandsModel
                {
                    Commands = list
                };
            }

            using JsonDocument document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                return new AtCommandsModel
                {
                    Commands = document.RootElement
                        .EnumerateArray()
                        .Select(element => element.ValueKind == JsonValueKind.String ? element.GetString() ?? string.Empty : element.ToString())
                        .ToList()
                };
            }

            throw new InvalidOperationException("The selected file does not contain a supported AT command list.");
        }

        private void SaveCommandsToFile(string filePath)
        {
            string extension = Path.GetExtension(filePath);
            AtCommandsModel model = CaptureAtCommands();

            if (extension.Equals(".txt", StringComparison.OrdinalIgnoreCase))
            {
                File.WriteAllLines(filePath, model.Commands, Encoding.UTF8);
                return;
            }

            string json = JsonSerializer.Serialize(model, CreateJsonSerializerOptions());
            File.WriteAllText(filePath, json, Encoding.UTF8);
        }
        private static JsonSerializerOptions CreateJsonSerializerOptions()
        {
            return new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                PropertyNameCaseInsensitive = true,
                WriteIndented = true
            };
        }
    }
}
