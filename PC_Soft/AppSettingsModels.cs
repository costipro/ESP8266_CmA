using System.IO.Ports;
using System.Text.Json.Serialization;

namespace ESP8266_CmA
{
    public sealed class SerialPortSettingsModel
    {
        public string PortName { get; set; } = string.Empty;
        public int BaudRate { get; set; } = 115200;
        public int DataBits { get; set; } = 8;
        public Parity Parity { get; set; } = Parity.None;
        public StopBits StopBits { get; set; } = StopBits.One;
        public Handshake Handshake { get; set; } = Handshake.None;
        public bool DtrEnable { get; set; }
        public bool RtsEnable { get; set; }
        public int ReadTimeout { get; set; } = 1000;
        public int WriteTimeout { get; set; } = 1000;
        public int RxMonitorFlushDelayMs { get; set; } = 50;
    }

    public sealed class CommandLineSuffixSettingsModel
    {
        public bool AppendCr { get; set; } = true;
        public bool AppendLf { get; set; } = true;
    }

    public sealed class CommandLineOverrideModel
    {
        public int LineNumber { get; set; }
        public bool AppendCr { get; set; } = true;
        public bool AppendLf { get; set; } = true;
    }

    public sealed class CommandSettingsModel
    {
        public bool ShowTx { get; set; } = true;
        public bool ShowRx { get; set; } = true;
        public bool ShowCr { get; set; } = true;
        public bool ShowLf { get; set; } = true;
        public bool DelimiterTx { get; set; } = true;
        public bool DelimiterRx { get; set; } = true;
        public List<CommandLineSuffixSettingsModel> Lines { get; set; } = [];
    }

    public sealed class AtCommandsModel
    {
        public List<string> Commands { get; set; } = [];
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<CommandLineSuffixSettingsModel>? Lines { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<CommandLineOverrideModel>? LineOverrides { get; set; }
    }

    public sealed class GeneralSettingsModel
    {
        public string ActiveTabName { get; set; } = string.Empty;
        public string LastMonitorSavePath { get; set; } = string.Empty;
        public string LastCommandImportPath { get; set; } = string.Empty;
        public string LastCommandExportPath { get; set; } = string.Empty;
        public string LastBrowseFilePath { get; set; } = string.Empty;
        public List<MonitorKeywordColorRuleModel> MonitorKeywordColorRules { get; set; } = [];
    }

    public sealed class MonitorKeywordColorRuleModel
    {
        public string Keyword { get; set; } = string.Empty;
        public int ColorArgb { get; set; } = Color.DarkGreen.ToArgb();
    }

    public readonly record struct SerialSignalSnapshot(bool CtsHolding, bool DsrHolding, bool CdHolding, bool DtrEnable, bool RtsEnable)
    {
        public static SerialSignalSnapshot Empty => new(false, false, false, false, false);
    }
}
