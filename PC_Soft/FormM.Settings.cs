namespace ESP8266_CmA
{
    public partial class FormM
    {
        private const string SerialPortSettingsFileName = "serial_port.json";
        private const string CommandSettingsFileName = "cmd_settings.json";
        private const string AtCommandsFileName = "AT_commands.json";
        private const string GeneralSettingsFileName = "general_settings.json";

        private void LoadPersistedSettings()
        {
            _isLoadingSettings = true;

            try
            {
                if (_settingsStore.TryLoad<SerialPortSettingsModel>(SerialPortSettingsFileName, out SerialPortSettingsModel? serialSettings) && serialSettings is not null)
                {
                    ApplySerialSettings(serialSettings);
                }

                if (_settingsStore.TryLoad<CommandSettingsModel>(CommandSettingsFileName, out CommandSettingsModel? commandSettings) && commandSettings is not null)
                {
                    ApplyCommandSettings(commandSettings);
                }

                if (_settingsStore.TryLoad<AtCommandsModel>(AtCommandsFileName, out AtCommandsModel? commandTexts) && commandTexts is not null)
                {
                    ApplyAtCommands(commandTexts);
                }

                if (_settingsStore.TryLoad<GeneralSettingsModel>(GeneralSettingsFileName, out GeneralSettingsModel? generalSettings) && generalSettings is not null)
                {
                    ApplyGeneralSettings(generalSettings);
                }

                toolStatusMode.Text = "Settings loaded.";
            }
            finally
            {
                _isLoadingSettings = false;
            }
        }

        private void SavePersistedSettings()
        {
            _settingsStore.Save(SerialPortSettingsFileName, CaptureSerialSettings());
            _settingsStore.Save(CommandSettingsFileName, CaptureCommandSettings());
            _settingsStore.Save(AtCommandsFileName, CaptureAtCommands());
            _settingsStore.Save(GeneralSettingsFileName, CaptureGeneralSettings());
        }

        private CommandSettingsModel CaptureCommandSettings()
        {
            return new CommandSettingsModel
            {
                ShowTx = chkShowTx.Checked,
                ShowRx = chkShowRx.Checked,
                ShowCr = chkShowCR.Checked,
                ShowLf = chkShowLF.Checked,
                DelimiterTx = chkDelimiterTx.Checked,
                DelimiterRx = chkDelimiterRx.Checked,
                Lines = _commandLines
                    .Select(control => new CommandLineSuffixSettingsModel
                    {
                        AppendCr = control.AppendCr,
                        AppendLf = control.AppendLf
                    })
                    .ToList()
            };
        }

        private void ApplyCommandSettings(CommandSettingsModel settings)
        {
            chkShowTx.Checked = settings.ShowTx;
            chkShowRx.Checked = settings.ShowRx;
            chkShowCR.Checked = settings.ShowCr;
            chkShowLF.Checked = settings.ShowLf;
            chkDelimiterTx.Checked = settings.DelimiterTx;
            chkDelimiterRx.Checked = settings.DelimiterRx;

            int limit = Math.Min(_commandLines.Count, settings.Lines.Count);
            for (int i = 0; i < limit; i++)
            {
                _commandLines[i].AppendCr = settings.Lines[i].AppendCr;
                _commandLines[i].AppendLf = settings.Lines[i].AppendLf;
            }
        }

        private AtCommandsModel CaptureAtCommands()
        {
            List<CommandLineOverrideModel> lineOverrides = _commandLines
                .Select((control, index) => new CommandLineOverrideModel
                {
                    LineNumber = index + 1,
                    AppendCr = control.AppendCr,
                    AppendLf = control.AppendLf
                })
                .Where(overrideModel => !overrideModel.AppendCr || !overrideModel.AppendLf)
                .ToList();

            return new AtCommandsModel
            {
                Commands = _commandLines
                    .Select(control => control.CommandText)
                    .ToList(),
                LineOverrides = lineOverrides.Count > 0 ? lineOverrides : null
            };
        }

        private void ApplyAtCommands(AtCommandsModel settings)
        {
            int limit = Math.Min(_commandLines.Count, settings.Commands.Count);
            for (int i = 0; i < limit; i++)
            {
                _commandLines[i].CommandText = settings.Commands[i];
            }

            ApplyAtCommandLineTransmissionSettings(settings);
        }

        private void ApplyAtCommandLineTransmissionSettings(AtCommandsModel settings)
        {
            if (settings.LineOverrides is { Count: > 0 })
            {
                foreach (CommandLineControl commandLine in _commandLines)
                {
                    commandLine.AppendCr = true;
                    commandLine.AppendLf = true;
                }

                foreach (CommandLineOverrideModel lineOverride in settings.LineOverrides)
                {
                    if (lineOverride.LineNumber < 1 || lineOverride.LineNumber > _commandLines.Count)
                    {
                        continue;
                    }

                    CommandLineControl commandLine = _commandLines[lineOverride.LineNumber - 1];
                    commandLine.AppendCr = lineOverride.AppendCr;
                    commandLine.AppendLf = lineOverride.AppendLf;
                }

                return;
            }

            if (settings.Lines is not { Count: > 0 })
            {
                return;
            }

            for (int i = 0; i < _commandLines.Count; i++)
            {
                bool appendCr = i < settings.Lines.Count ? settings.Lines[i].AppendCr : true;
                bool appendLf = i < settings.Lines.Count ? settings.Lines[i].AppendLf : true;
                _commandLines[i].AppendCr = appendCr;
                _commandLines[i].AppendLf = appendLf;
            }
        }

        private GeneralSettingsModel CaptureGeneralSettings()
        {
            return new GeneralSettingsModel
            {
                ActiveTabName = tabMain.SelectedTab?.Name ?? tabCommands.Name,
                LastMonitorSavePath = _lastMonitorSavePath,
                LastCommandImportPath = _lastCommandImportPath,
                LastCommandExportPath = _lastCommandExportPath,
                LastBrowseFilePath = _lastBrowseFilePath,
                MonitorKeywordColorRules = CaptureMonitorKeywordColorRules()
            };
        }

        private void ApplyGeneralSettings(GeneralSettingsModel settings)
        {
            TabPage? page = tabMain.TabPages
                .Cast<TabPage>()
                .FirstOrDefault(tabPage => string.Equals(tabPage.Name, settings.ActiveTabName, StringComparison.Ordinal));

            if (page is not null)
            {
                tabMain.SelectedTab = page;
            }

            _lastMonitorSavePath = NormalizeStoredPath(settings.LastMonitorSavePath);
            _lastCommandImportPath = NormalizeStoredPath(settings.LastCommandImportPath);
            _lastCommandExportPath = NormalizeStoredPath(settings.LastCommandExportPath);
            _lastBrowseFilePath = NormalizeStoredPath(settings.LastBrowseFilePath);
            ApplyMonitorKeywordColorRules(settings.MonitorKeywordColorRules);
        }

        private static string NormalizeStoredPath(string? path)
        {
            return string.IsNullOrWhiteSpace(path) ? string.Empty : path.Trim();
        }

        private void RememberLastPath(ref string targetPath, string selectedPath)
        {
            if (string.IsNullOrWhiteSpace(selectedPath))
            {
                return;
            }

            targetPath = Path.GetFullPath(selectedPath.Trim());
        }

        private string ResolveDialogDirectory(string primaryPath, params string?[] fallbackPaths)
        {
            string? directory = TryResolveExistingDirectory(primaryPath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                return directory;
            }

            foreach (string? fallbackPath in fallbackPaths)
            {
                directory = TryResolveExistingDirectory(fallbackPath);
                if (!string.IsNullOrWhiteSpace(directory))
                {
                    return directory;
                }
            }

            if (Directory.Exists(_settingsStore.StorageDirectory))
            {
                return _settingsStore.StorageDirectory;
            }

            return AppContext.BaseDirectory;
        }

        private static string? TryResolveExistingDirectory(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return null;
            }

            string trimmedPath = path.Trim();
            if (Directory.Exists(trimmedPath))
            {
                return Path.GetFullPath(trimmedPath);
            }

            string? directory = Path.GetDirectoryName(trimmedPath);
            if (!string.IsNullOrWhiteSpace(directory) && Directory.Exists(directory))
            {
                return Path.GetFullPath(directory);
            }

            return null;
        }

        private void FormM_FormClosing(object? sender, FormClosingEventArgs e)
        {
            try
            {
                _signalRefreshTimer?.Stop();
                _rxMonitorFlushTimer?.Stop();
                _rxMonitorBuffer.Clear();
                _serialPortService.Close();
                SavePersistedSettings();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
