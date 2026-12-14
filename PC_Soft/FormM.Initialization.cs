using System.IO.Ports;

namespace ESP8266_CmA
{
    public partial class FormM
    {
        private readonly JsonSettingsStore _settingsStore = new("ESP8266_TestTool");
        private readonly EspSerialPortService _serialPortService = new();
        private readonly List<CommandLineControl> _commandLines = [];
        private readonly string[] _standardBaudRates = ["300", "600", "1200", "1800", "2400", "4800", "7200", "9600", "14400", "19200", "28800", "38400", "56000", "57600", "115200"];
        private static readonly TimeSpan SignalIndicatorHoldDuration = TimeSpan.FromMilliseconds(500);
        private readonly Dictionary<SerialLedSignal, Label> _signalLedLabels = [];
        private readonly Dictionary<SerialLedSignal, Color> _signalLedActiveColors = [];
        private readonly Dictionary<SerialLedSignal, DateTime> _signalLedActiveUntilUtc = [];
        private System.Windows.Forms.Timer? _signalRefreshTimer;
        private bool _isLoadingSettings;
        private Color _signalLedInactiveColor;

        private void InitializeRuntime(Action<string>? progressReporter = null)
        {
            _runtimeReady = false;

            progressReporter?.Invoke("Preparing command controls...");
            CacheCommandLineControls();
            InitializeCommandLineIndexes();

            progressReporter?.Invoke("Preparing monitor...");
            InitializeMonitorControls();
            InitializeRxMonitorFlushTimer();
            InitializeInfoControls();

            progressReporter?.Invoke("Preparing serial UI...");
            InitializeSignalLeds();
            InitializeSerialControlOptions();

            progressReporter?.Invoke("Applying UI styles...");
            InitializeButtonColors();
            InitializeButtonHoverEvents();

            progressReporter?.Invoke("Starting runtime services...");
            InitializeSignalRefreshTimer();
            InitializeFormEventHandlers();

            progressReporter?.Invoke("Loading saved settings...");
            LoadPersistedSettings();

            progressReporter?.Invoke("Finalizing layout...");
            UpdateCommandsLayout();
            UpdateSerialUiState();

            _runtimeReady = true;
            progressReporter?.Invoke("Startup completed.");
        }

        private void CacheCommandLineControls()
        {
            _commandLines.Clear();
            _commandLines.AddRange(
                tableLayoutCommands.Controls
                    .OfType<CommandLineControl>()
                    .OrderBy(control => tableLayoutCommands.GetRow(control)));

            foreach (CommandLineControl commandLine in _commandLines)
            {
                commandLine.SendRequested -= CommandLineControl_SendRequested;
                commandLine.SendRequested += CommandLineControl_SendRequested;
            }
        }

        private void InitializeMonitorControls()
        {
            txtMonitor.ReadOnly = true;
            txtMonitor.BackColor = Color.White;
            txtMonitor.ForeColor = SystemColors.WindowText;
            txtMonitor.HideSelection = false;
        }

        private void InitializeSerialControlOptions()
        {
            cmbPortName.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBaudRate.Items.Clear();
            cmbBaudRate.Items.AddRange(_standardBaudRates.Cast<object>().ToArray());

            cmbDataBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDataBits.Items.Clear();
            cmbDataBits.Items.AddRange(["5", "6", "7", "8"]);

            cmbParity.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParity.Items.Clear();
            cmbParity.Items.AddRange(Enum.GetNames<Parity>());

            cmbStopBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStopBits.Items.Clear();
            cmbStopBits.Items.AddRange(["None", "One", "Two", "OnePointFive"]);

            cmbHandshake.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHandshake.Items.Clear();
            cmbHandshake.Items.AddRange(["None", "XOnXOff", "RequestToSend", "RequestToSendXOnXOff"]);

            SelectComboValue(cmbBaudRate, "115200");
            SelectComboValue(cmbDataBits, "8");
            SelectComboValue(cmbParity, Parity.None.ToString());
            SelectComboValue(cmbStopBits, StopBits.One.ToString());
            SelectComboValue(cmbHandshake, Handshake.None.ToString());

            nudReadTimeout.Value = 1000;
            nudWriteTimeout.Value = 1000;
            nudRxMonitorFlushDelay.Value = DefaultRxMonitorFlushDelayMs;
            chkDtrEnable.Checked = false;
            chkRtsEnable.Checked = false;

            RefreshAvailablePorts();
            UpdateSignalIndicators(SerialSignalSnapshot.Empty);
        }

        private void InitializeSignalLeds()
        {
            _signalLedLabels.Clear();
            _signalLedLabels.Add(SerialLedSignal.Dcd, lblLedDCD);
            _signalLedLabels.Add(SerialLedSignal.Rxd, lblLedRXD);
            _signalLedLabels.Add(SerialLedSignal.Txd, lblLedTXD);
            _signalLedLabels.Add(SerialLedSignal.Dtr, lblLedDTR);
            _signalLedLabels.Add(SerialLedSignal.Dsr, lblLedDSR);
            _signalLedLabels.Add(SerialLedSignal.Rts, lblLedRTS);
            _signalLedLabels.Add(SerialLedSignal.Cts, lblLedCTS);
            _signalLedLabels.Add(SerialLedSignal.Ri, lblLedRI);

            _signalLedActiveColors.Clear();
            foreach ((SerialLedSignal signal, Label ledLabel) in _signalLedLabels)
            {
                _signalLedActiveColors[signal] = ledLabel.BackColor;
            }

            _signalLedInactiveColor = lblLedGND.BackColor;
            ApplySignalIndicatorColors();
        }

        private void InitializeSignalRefreshTimer()
        {
            _signalRefreshTimer = new System.Windows.Forms.Timer
            {
                Interval = 250
            };
            _signalRefreshTimer.Tick += SignalRefreshTimer_Tick;
            _signalRefreshTimer.Start();
        }

        private void InitializeFormEventHandlers()
        {
            tabMain.SelectedIndexChanged -= TabMain_SelectedIndexChanged;
            tabMain.SelectedIndexChanged += TabMain_SelectedIndexChanged;

            panelCommandsScroll.Resize -= PanelCommandsScroll_Resize;
            panelCommandsScroll.Resize += PanelCommandsScroll_Resize;

            splitCommands.Resize -= SplitCommands_Resize;
            splitCommands.Resize += SplitCommands_Resize;

            splitCommands.SplitterMoved -= SplitCommands_SplitterMoved;
            splitCommands.SplitterMoved += SplitCommands_SplitterMoved;

            btnClearMonitor.Click -= BtnClearMonitor_Click;
            btnClearMonitor.Click += BtnClearMonitor_Click;

            btnSaveMonitor.Click -= BtnSaveMonitor_Click;
            btnSaveMonitor.Click += BtnSaveMonitor_Click;

            btnImportCommands.Click -= BtnImportCommands_Click;
            btnImportCommands.Click += BtnImportCommands_Click;

            btnExportCommands.Click -= BtnExportCommands_Click;
            btnExportCommands.Click += BtnExportCommands_Click;

            btnRefreshPorts.Click -= BtnRefreshPorts_Click;
            btnRefreshPorts.Click += BtnRefreshPorts_Click;

            cmbPortName.SelectedIndexChanged -= CmbPortName_SelectedIndexChanged;
            cmbPortName.SelectedIndexChanged += CmbPortName_SelectedIndexChanged;

            btnOpenPort.Click -= BtnOpenPort_Click;
            btnOpenPort.Click += BtnOpenPort_Click;

            btnClosePort.Click -= BtnClosePort_Click;
            btnClosePort.Click += BtnClosePort_Click;

            btnBrowseFile.Click -= BtnBrowseFile_Click;
            btnBrowseFile.Click += BtnBrowseFile_Click;

            btnOpenPdf.Click -= BtnOpenPdf_Click;
            btnOpenPdf.Click += BtnOpenPdf_Click;

            btnAppInfo.Click -= BtnAppInfo_Click;
            btnAppInfo.Click += BtnAppInfo_Click;

            btnATcmd.Click -= BtnATcmd_Click;
            btnATcmd.Click += BtnATcmd_Click;

            btnEspModule.Click -= BtnEspModule_Click;
            btnEspModule.Click += BtnEspModule_Click;

            chkDtrEnable.CheckedChanged -= SerialOutputSignal_CheckedChanged;
            chkDtrEnable.CheckedChanged += SerialOutputSignal_CheckedChanged;

            chkRtsEnable.CheckedChanged -= SerialOutputSignal_CheckedChanged;
            chkRtsEnable.CheckedChanged += SerialOutputSignal_CheckedChanged;

            nudRxMonitorFlushDelay.ValueChanged -= NudRxMonitorFlushDelay_ValueChanged;
            nudRxMonitorFlushDelay.ValueChanged += NudRxMonitorFlushDelay_ValueChanged;

            Shown -= FormM_Shown;
            Shown += FormM_Shown;

            FormClosing -= FormM_FormClosing;
            FormClosing += FormM_FormClosing;

            _serialPortService.BytesReceived -= SerialPortService_BytesReceived;
            _serialPortService.BytesReceived += SerialPortService_BytesReceived;

            _serialPortService.CommunicationError -= SerialPortService_CommunicationError;
            _serialPortService.CommunicationError += SerialPortService_CommunicationError;

            _serialPortService.PortStateChanged -= SerialPortService_PortStateChanged;
            _serialPortService.PortStateChanged += SerialPortService_PortStateChanged;

            _serialPortService.RingDetected -= SerialPortService_RingDetected;
            _serialPortService.RingDetected += SerialPortService_RingDetected;
        }

        private void PanelCommandsScroll_Resize(object? sender, EventArgs e)
        {
            UpdateCommandsLayout();
        }

        private static void SelectComboValue(ComboBox comboBox, string value)
        {
            int index = comboBox.FindStringExact(value);
            if (index >= 0)
            {
                comboBox.SelectedIndex = index;
            }
        }
    }
}
