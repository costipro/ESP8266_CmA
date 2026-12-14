using System.IO.Ports;

namespace ESP8266_CmA
{
    public partial class FormM
    {
        private const string NoPortDetectedText = "No serial port detected";
        private enum SerialLedSignal
        {
            Dcd,
            Rxd,
            Txd,
            Dtr,
            Dsr,
            Rts,
            Cts,
            Ri
        }

        private void BtnRefreshPorts_Click(object? sender, EventArgs e)
        {
            RefreshAvailablePorts(cmbPortName.SelectedItem?.ToString());
        }

        private void CmbPortName_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdatePortNameVisualState();
            UpdateSerialUiState();
        }

        private void BtnOpenPort_Click(object? sender, EventArgs e)
        {
            SerialPortSettingsModel settings = CaptureSerialSettings();

            if (string.IsNullOrWhiteSpace(settings.PortName))
            {
                MessageBox.Show(this, "Select an active serial port.", "Serial port", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                _serialPortService.Open(settings);
                UpdateSerialUiState();
                UpdateSignalIndicatorsFromPort();
                toolStatusMode.Text = $"Port {settings.PortName} opened.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Open port failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                toolStatusMode.Text = "Open port failed.";
                UpdateSerialUiState();
            }
        }

        private void BtnClosePort_Click(object? sender, EventArgs e)
        {
            _serialPortService.Close();
            UpdateSerialUiState();
            UpdateSignalIndicators(SerialSignalSnapshot.Empty);
            toolStatusMode.Text = "Port closed.";
        }

        private void SerialOutputSignal_CheckedChanged(object? sender, EventArgs e)
        {
            if (_isLoadingSettings)
            {
                return;
            }

            _serialPortService.ApplyOutputSignals(chkDtrEnable.Checked, chkRtsEnable.Checked);
            UpdateSignalIndicatorsFromPort();
        }

        private void SerialPortService_BytesReceived(object? sender, byte[] data)
        {
            if (!IsHandleCreated || IsDisposed)
            {
                return;
            }

            BeginInvoke(new Action(() =>
            {
                QueueRxMonitorBytes(data);
                RefreshSignalIndicator(SerialLedSignal.Rxd);
                UpdateSignalIndicatorsFromPort();
            }));
        }

        private void SerialPortService_CommunicationError(object? sender, string message)
        {
            if (!IsHandleCreated || IsDisposed)
            {
                return;
            }

            BeginInvoke(new Action(() =>
            {
                toolStatusMode.Text = message;
                UpdateSignalIndicatorsFromPort();
            }));
        }

        private void SerialPortService_RingDetected(object? sender, EventArgs e)
        {
            if (!IsHandleCreated || IsDisposed)
            {
                return;
            }

            BeginInvoke(new Action(() =>
            {
                RefreshSignalIndicator(SerialLedSignal.Ri);
            }));
        }

        private void SerialPortService_PortStateChanged(object? sender, EventArgs e)
        {
            if (!IsHandleCreated || IsDisposed)
            {
                return;
            }

            BeginInvoke(new Action(() =>
            {
                UpdateSerialUiState();
                UpdateSignalIndicatorsFromPort();
            }));
        }

        private void SignalRefreshTimer_Tick(object? sender, EventArgs e)
        {
            if (_serialPortService.IsOpen)
            {
                UpdateSignalIndicatorsFromPort();
                return;
            }

            ApplySignalIndicatorColors();
        }

        private void RefreshAvailablePorts(string? preferredPortName = null)
        {
            string[] ports = _serialPortService.GetPortNames();

            cmbPortName.BeginUpdate();
            try
            {
                cmbPortName.Items.Clear();

                if (ports.Length == 0)
                {
                    cmbPortName.Items.Add(NoPortDetectedText);
                    cmbPortName.SelectedIndex = 0;
                }
                else
                {
                    cmbPortName.Items.AddRange(ports.Cast<object>().ToArray());

                    string selection = preferredPortName is not null && ports.Contains(preferredPortName, StringComparer.OrdinalIgnoreCase)
                        ? preferredPortName
                        : ports[0];

                    SelectComboValue(cmbPortName, selection);
                }
            }
            finally
            {
                cmbPortName.EndUpdate();
            }

            UpdatePortNameVisualState();
            UpdateSerialUiState();
        }

        private SerialPortSettingsModel CaptureSerialSettings()
        {
            return new SerialPortSettingsModel
            {
                PortName = HasDetectedPortSelection() ? cmbPortName.SelectedItem?.ToString() ?? string.Empty : string.Empty,
                BaudRate = int.TryParse(cmbBaudRate.Text, out int baudRate) ? baudRate : 115200,
                DataBits = int.TryParse(cmbDataBits.Text, out int dataBits) ? dataBits : 8,
                Parity = Enum.TryParse(cmbParity.Text, true, out Parity parity) ? parity : Parity.None,
                StopBits = Enum.TryParse(cmbStopBits.Text, true, out StopBits stopBits) ? stopBits : StopBits.One,
                Handshake = Enum.TryParse(cmbHandshake.Text, true, out Handshake handshake) ? handshake : Handshake.None,
                DtrEnable = chkDtrEnable.Checked,
                RtsEnable = chkRtsEnable.Checked,
                ReadTimeout = decimal.ToInt32(nudReadTimeout.Value),
                WriteTimeout = decimal.ToInt32(nudWriteTimeout.Value),
                RxMonitorFlushDelayMs = decimal.ToInt32(nudRxMonitorFlushDelay.Value)
            };
        }

        private void ApplySerialSettings(SerialPortSettingsModel settings)
        {
            RefreshAvailablePorts(settings.PortName);
            SelectComboValue(cmbBaudRate, settings.BaudRate.ToString());
            SelectComboValue(cmbDataBits, settings.DataBits.ToString());
            SelectComboValue(cmbParity, settings.Parity.ToString());
            SelectComboValue(cmbStopBits, settings.StopBits.ToString());
            SelectComboValue(cmbHandshake, settings.Handshake.ToString());

            nudReadTimeout.Value = Math.Clamp(settings.ReadTimeout, decimal.ToInt32(nudReadTimeout.Minimum), decimal.ToInt32(nudReadTimeout.Maximum));
            nudWriteTimeout.Value = Math.Clamp(settings.WriteTimeout, decimal.ToInt32(nudWriteTimeout.Minimum), decimal.ToInt32(nudWriteTimeout.Maximum));
            nudRxMonitorFlushDelay.Value = Math.Clamp(settings.RxMonitorFlushDelayMs, decimal.ToInt32(nudRxMonitorFlushDelay.Minimum), decimal.ToInt32(nudRxMonitorFlushDelay.Maximum));
            chkDtrEnable.Checked = settings.DtrEnable;
            chkRtsEnable.Checked = settings.RtsEnable;
        }

        private void UpdateSerialUiState()
        {
            bool isOpen = _serialPortService.IsOpen;
            bool hasDetectedPort = HasDetectedPortSelection();

            btnOpenPort.Enabled = !isOpen && hasDetectedPort;
            btnClosePort.Enabled = isOpen;
            btnRefreshPorts.Enabled = !isOpen;

            cmbPortName.Enabled = !isOpen;
            cmbBaudRate.Enabled = !isOpen;
            cmbDataBits.Enabled = !isOpen;
            cmbParity.Enabled = !isOpen;
            cmbStopBits.Enabled = !isOpen;
            cmbHandshake.Enabled = !isOpen;
            nudReadTimeout.Enabled = !isOpen;
            nudWriteTimeout.Enabled = !isOpen;

            toolStatusPort.Text = isOpen
                ? $"Serial: {_serialPortService.PortName} open"
                : hasDetectedPort ? "Serial: closed" : "Serial: port not detected";
        }

        private void UpdateSignalIndicatorsFromPort()
        {
            UpdateSignalIndicators(_serialPortService.GetSignalSnapshot());
        }

        private void UpdateSignalIndicators(SerialSignalSnapshot snapshot)
        {
            DateTime now = DateTime.UtcNow;
            RefreshSignalIndicatorState(SerialLedSignal.Cts, snapshot.CtsHolding, now);
            RefreshSignalIndicatorState(SerialLedSignal.Dsr, snapshot.DsrHolding, now);
            RefreshSignalIndicatorState(SerialLedSignal.Dcd, snapshot.CdHolding, now);
            RefreshSignalIndicatorState(SerialLedSignal.Dtr, snapshot.DtrEnable, now);
            RefreshSignalIndicatorState(SerialLedSignal.Rts, snapshot.RtsEnable, now);
            ApplySignalIndicatorColors(now);
        }

        private void RefreshSignalIndicator(SerialLedSignal signal)
        {
            _signalLedActiveUntilUtc[signal] = DateTime.UtcNow + SignalIndicatorHoldDuration;
            ApplySignalIndicatorColors();
        }

        private void RefreshSignalIndicatorState(SerialLedSignal signal, bool isActive, DateTime now)
        {
            if (isActive)
            {
                _signalLedActiveUntilUtc[signal] = now + SignalIndicatorHoldDuration;
            }
        }

        private void ApplySignalIndicatorColors()
        {
            ApplySignalIndicatorColors(DateTime.UtcNow);
        }

        private void ApplySignalIndicatorColors(DateTime now)
        {
            foreach ((SerialLedSignal signal, Label ledLabel) in _signalLedLabels)
            {
                bool isActive = _signalLedActiveUntilUtc.TryGetValue(signal, out DateTime activeUntilUtc)
                    && activeUntilUtc > now;

                if (!isActive && _signalLedActiveUntilUtc.ContainsKey(signal))
                {
                    _signalLedActiveUntilUtc.Remove(signal);
                }

                ledLabel.BackColor = isActive
                    ? _signalLedActiveColors[signal]
                    : _signalLedInactiveColor;
            }

            lblLedGND.BackColor = _signalLedInactiveColor;
        }

        private bool HasDetectedPortSelection()
        {
            string? selectedPort = cmbPortName.SelectedItem?.ToString();
            return !string.IsNullOrWhiteSpace(selectedPort)
                && !string.Equals(selectedPort, NoPortDetectedText, StringComparison.Ordinal);
        }

        private void UpdatePortNameVisualState()
        {
            bool hasDetectedPort = HasDetectedPortSelection();
            cmbPortName.ForeColor = hasDetectedPort ? SystemColors.WindowText : Color.Firebrick;
            cmbPortName.BackColor = hasDetectedPort ? SystemColors.Window : Color.MistyRose;
        }
    }
}
