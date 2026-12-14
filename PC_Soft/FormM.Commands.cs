using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ESP8266_CmA
{
    public partial class FormM
    {
        private readonly record struct CommandPayload(byte[] Bytes, string MonitorText);
        private const string TxBeginDelimiter = "<----- TX begin message ----->";
        private const string TxEndDelimiter = "<----- TX end message ----->";
        private const string RxBeginDelimiter = "<----- RX begin message ----->";
        private const string RxEndDelimiter = "<----- RX end message ----->";
        private const int DefaultRxMonitorFlushDelayMs = 50;
        private static readonly Color MonitorWarningColor = Color.Firebrick;
        private static readonly Regex LengthMacroRegex = new(@"\{\{len:(\d{1,3})\}\}", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private readonly List<byte> _rxMonitorBuffer = [];
        private System.Windows.Forms.Timer? _rxMonitorFlushTimer;

        private void CommandLineControl_SendRequested(object? sender, EventArgs e)
        {
            if (sender is not CommandLineControl commandLine)
            {
                return;
            }

            CommandPayload payload = BuildPayload(commandLine);
            if (payload.Bytes.Length == 0)
            {
                toolStatusMode.Text = $"Command {commandLine.LineIndex} is empty.";
                return;
            }

            AppendMonitorForTx(payload.MonitorText);

            if (!_serialPortService.IsOpen)
            {
                string warningMessage = HasDetectedPortSelection()
                    ? "Serial port is closed. Open the port before sending."
                    : "No serial port detected. Connect the device and refresh ports.";

                AppendMonitorWarning(warningMessage);
                toolStatusMode.Text = warningMessage;
                return;
            }

            try
            {
                _serialPortService.Send(payload.Bytes);
                RefreshSignalIndicator(SerialLedSignal.Txd);
                toolStatusMode.Text = $"TX line {commandLine.LineIndex} sent.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Send failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                toolStatusMode.Text = "Send failed.";
            }
        }

        private CommandPayload BuildPayload(CommandLineControl commandLine)
        {
            byte[] bytes = BuildPayloadBytes(commandLine, new HashSet<CommandLineControl>());
            return new CommandPayload(bytes, BuildMonitorText(commandLine));
        }

        private byte[] BuildPayloadBytes(CommandLineControl commandLine, HashSet<CommandLineControl> resolutionStack)
        {
            if (!resolutionStack.Add(commandLine))
            {
                throw new InvalidOperationException($"Circular length macro detected at line {commandLine.LineIndex}.");
            }

            try
            {
                string resolvedText = ResolveLengthMacros(commandLine.CommandText, resolutionStack);
                byte[] body = DecodeCommandText(resolvedText, commandLine.LineIndex);
                int suffixLength = (commandLine.AppendCr ? 1 : 0) + (commandLine.AppendLf ? 1 : 0);
                byte[] payload = new byte[body.Length + suffixLength];

                Buffer.BlockCopy(body, 0, payload, 0, body.Length);

                int offset = body.Length;
                if (commandLine.AppendCr)
                {
                    payload[offset++] = (byte)'\r';
                }

                if (commandLine.AppendLf)
                {
                    payload[offset] = (byte)'\n';
                }

                return payload;
            }
            finally
            {
                resolutionStack.Remove(commandLine);
            }
        }

        private string ResolveLengthMacros(string commandText, HashSet<CommandLineControl> resolutionStack)
        {
            return LengthMacroRegex.Replace(
                commandText,
                match =>
                {
                    int lineNumber = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
                    if (lineNumber < 1 || lineNumber > _commandLines.Count)
                    {
                        throw new InvalidOperationException($"Length macro references invalid line {lineNumber}.");
                    }

                    CommandLineControl referencedLine = _commandLines[lineNumber - 1];
                    byte[] referencedPayload = BuildPayloadBytes(referencedLine, resolutionStack);
                    return referencedPayload.Length.ToString(CultureInfo.InvariantCulture);
                });
        }

        private static byte[] DecodeCommandText(string text, string lineIndex)
        {
            List<byte> bytes = new(text.Length);

            for (int i = 0; i < text.Length; i++)
            {
                char current = text[i];
                if (current != '\\')
                {
                    AppendLiteralByte(bytes, current, lineIndex);
                    continue;
                }

                if (i == text.Length - 1)
                {
                    throw new InvalidOperationException($"Incomplete escape sequence at line {lineIndex}.");
                }

                char escaped = text[++i];
                switch (escaped)
                {
                    case '\\':
                        bytes.Add((byte)'\\');
                        break;

                    case 'r':
                        bytes.Add((byte)'\r');
                        break;

                    case 'n':
                        bytes.Add((byte)'\n');
                        break;

                    case 't':
                        bytes.Add((byte)'\t');
                        break;

                    case '0':
                        bytes.Add(0x00);
                        break;

                    case 'x':
                    case 'X':
                        if ((i + 2) >= text.Length)
                        {
                            throw new InvalidOperationException($"Incomplete hex escape at line {lineIndex}.");
                        }

                        string hexValue = text.Substring(i + 1, 2);
                        if (!byte.TryParse(hexValue, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte parsedByte))
                        {
                            throw new InvalidOperationException($"Invalid hex escape '\\x{hexValue}' at line {lineIndex}.");
                        }

                        bytes.Add(parsedByte);
                        i += 2;
                        break;

                    default:
                        throw new InvalidOperationException($"Unsupported escape '\\{escaped}' at line {lineIndex}.");
                }
            }

            return [.. bytes];
        }

        private static void AppendLiteralByte(List<byte> bytes, char value, string lineIndex)
        {
            if (value > byte.MaxValue)
            {
                throw new InvalidOperationException($"Character U+{(int)value:X4} at line {lineIndex} cannot be sent as a single byte.");
            }

            bytes.Add((byte)value);
        }

        private static string BuildMonitorText(CommandLineControl commandLine)
        {
            StringBuilder builder = new(commandLine.CommandText);

            if (commandLine.AppendCr)
            {
                builder.Append('\r');
            }

            if (commandLine.AppendLf)
            {
                builder.Append('\n');
            }

            return builder.ToString();
        }

        private void AppendMonitorForTx(string payload)
        {
            if (!chkShowTx.Checked)
            {
                return;
            }

            bool showDelimiter = chkDelimiterTx.Checked;
            AppendMonitorEntry(
                showDelimiter ? "TX message:" : null,
                payload,
                false,
                showDelimiter ? TxBeginDelimiter : null,
                showDelimiter ? TxEndDelimiter : null);
        }

        private void AppendMonitorForRx(byte[] payload)
        {
            if (!chkShowRx.Checked)
            {
                return;
            }

            string monitorText = BuildRxMonitorText(payload);
            bool showDelimiter = chkDelimiterRx.Checked;
            AppendMonitorEntry(
                showDelimiter ? "RX message:" : null,
                monitorText,
                true,
                showDelimiter ? RxBeginDelimiter : null,
                showDelimiter ? RxEndDelimiter : null,
                ResolveRxMonitorEntryColor(monitorText));
        }

        private void AppendMonitorEntry(string? header, string payload, bool payloadAlreadyFormatted, string? beginDelimiter, string? endDelimiter, Color? textColor = null)
        {
            StringBuilder builder = new();
            if (txtMonitor.TextLength > 0)
            {
                builder.AppendLine();
            }

            if (header is not null)
            {
                builder.AppendLine(header);
            }

            if (beginDelimiter is not null)
            {
                builder.AppendLine(beginDelimiter);
            }

            string displayPayload = payloadAlreadyFormatted ? payload : FormatMonitorMessage(payload);
            bool payloadEndsWithLineBreak = payloadAlreadyFormatted ? EndsWithLineBreak(displayPayload) : EndsWithLineBreak(payload);
            bool showQuotedPayload = chkShowCR.Checked || chkShowLF.Checked;

            if (showQuotedPayload)
            {
                builder.Append('"');
                builder.Append(displayPayload);
                builder.AppendLine("\"");
            }
            else
            {
                builder.Append(displayPayload);

                if (endDelimiter is not null && !payloadEndsWithLineBreak)
                {
                    builder.AppendLine();
                }
            }

            if (endDelimiter is not null)
            {
                builder.AppendLine(endDelimiter);
            }

            AppendMonitorColoredText(builder.ToString(), textColor ?? SystemColors.WindowText);
        }

        private void InitializeRxMonitorFlushTimer()
        {
            _rxMonitorFlushTimer = new System.Windows.Forms.Timer();
            UpdateRxMonitorFlushDelay();
            _rxMonitorFlushTimer.Tick += RxMonitorFlushTimer_Tick;
        }

        private void QueueRxMonitorBytes(byte[] data)
        {
            if (data.Length == 0)
            {
                return;
            }

            _rxMonitorBuffer.AddRange(data);
            UpdateRxMonitorFlushDelay();
            _rxMonitorFlushTimer?.Stop();
            _rxMonitorFlushTimer?.Start();
        }

        private void NudRxMonitorFlushDelay_ValueChanged(object? sender, EventArgs e)
        {
            UpdateRxMonitorFlushDelay();

            if (_rxMonitorBuffer.Count > 0)
            {
                _rxMonitorFlushTimer?.Stop();
                _rxMonitorFlushTimer?.Start();
            }
        }

        private void RxMonitorFlushTimer_Tick(object? sender, EventArgs e)
        {
            FlushRxMonitorBuffer();
        }

        private void FlushRxMonitorBuffer()
        {
            _rxMonitorFlushTimer?.Stop();

            if (_rxMonitorBuffer.Count == 0)
            {
                return;
            }

            byte[] payload = [.. _rxMonitorBuffer];
            _rxMonitorBuffer.Clear();
            AppendMonitorForRx(payload);
            toolStatusMode.Text = $"RX {payload.Length} byte(s).";
        }

        private void UpdateRxMonitorFlushDelay()
        {
            if (_rxMonitorFlushTimer is not null)
            {
                _rxMonitorFlushTimer.Interval = GetRxMonitorFlushDelayMs();
            }
        }

        private int GetRxMonitorFlushDelayMs()
        {
            return decimal.ToInt32(nudRxMonitorFlushDelay.Value);
        }

        private string BuildRxMonitorText(byte[] data)
        {
            StringBuilder builder = new();
            AppendFormattedBytes(builder, data);

            return builder.ToString();
        }

        private void AppendFormattedBytes(StringBuilder builder, ReadOnlySpan<byte> data)
        {
            for (int i = 0; i < data.Length; i++)
            {
                byte value = data[i];
                switch (value)
                {
                    case (byte)'\\':
                        builder.Append("\\\\");
                        break;

                    case (byte)'\r':
                        if (chkShowCR.Checked)
                        {
                            builder.Append("\\r");
                        }
                        else
                        {
                            if (!chkShowLF.Checked && i + 1 < data.Length && data[i + 1] == (byte)'\n')
                            {
                                i++;
                            }

                            builder.Append(Environment.NewLine);
                        }
                        break;

                    case (byte)'\n':
                        if (chkShowLF.Checked)
                        {
                            builder.Append("\\n");
                        }
                        else
                        {
                            builder.Append(Environment.NewLine);
                        }
                        break;

                    case (byte)'\t':
                        builder.Append("\\t");
                        break;

                    default:
                        if (value >= 0x20 && value <= 0x7E)
                        {
                            builder.Append((char)value);
                        }
                        else
                        {
                            builder.Append("\\x");
                            builder.Append(value.ToString("X2", CultureInfo.InvariantCulture));
                        }
                        break;
                }
            }
        }

        private void AppendMonitorWarning(string message)
        {
            StringBuilder builder = new();
            if (txtMonitor.TextLength > 0)
            {
                builder.AppendLine();
            }

            builder.AppendLine("Warning:");
            builder.Append('"');
            builder.Append(message);
            builder.AppendLine("\"");

            AppendMonitorColoredText(builder.ToString(), MonitorWarningColor);
        }

        private void AppendMonitorColoredText(string text, Color color)
        {
            txtMonitor.SelectionStart = txtMonitor.TextLength;
            txtMonitor.SelectionLength = 0;
            txtMonitor.SelectionColor = color;
            txtMonitor.AppendText(text);
            txtMonitor.SelectionColor = SystemColors.WindowText;
            txtMonitor.SelectionStart = txtMonitor.TextLength;
            txtMonitor.SelectionLength = 0;
            txtMonitor.ScrollToCaret();
        }

        private string FormatMonitorMessage(string payload)
        {
            if (!chkShowCR.Checked && !chkShowLF.Checked)
            {
                return NormalizeMonitorLineEndings(payload);
            }

            StringBuilder builder = new(payload.Length);

            foreach (char character in payload)
            {
                switch (character)
                {
                    case '\\':
                        builder.Append("\\\\");
                        break;
                    case '\r':
                        if (chkShowCR.Checked)
                        {
                            builder.Append("\\r");
                        }
                        else
                        {
                            builder.Append('\r');
                        }
                        break;
                    case '\n':
                        if (chkShowLF.Checked)
                        {
                            builder.Append("\\n");
                        }
                        else
                        {
                            builder.Append('\n');
                        }
                        break;
                    case '\t':
                        builder.Append("\\t");
                        break;
                    default:
                        builder.Append(character);
                        break;
                }
            }

            return builder.ToString();
        }

        private static string NormalizeMonitorLineEndings(string payload)
        {
            string normalized = payload
                .Replace("\r\n", "\n", StringComparison.Ordinal)
                .Replace('\r', '\n');

            if (Environment.NewLine != "\n")
            {
                normalized = normalized.Replace("\n", Environment.NewLine, StringComparison.Ordinal);
            }

            return normalized;
        }

        private static bool EndsWithLineBreak(string text)
        {
            return text.EndsWith('\r') || text.EndsWith('\n');
        }

        private void BtnClearMonitor_Click(object? sender, EventArgs e)
        {
            _rxMonitorFlushTimer?.Stop();
            _rxMonitorBuffer.Clear();
            txtMonitor.Clear();
            toolStatusMode.Text = "Monitor cleared.";
        }

        private void BtnSaveMonitor_Click(object? sender, EventArgs e)
        {
            FlushRxMonitorBuffer();

            if (txtMonitor.TextLength == 0)
            {
                toolStatusMode.Text = "Monitor is empty.";
                MessageBox.Show(this, "Monitor is empty. Nothing to save.", "Save Monitor", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string initialDirectory = ResolveDialogDirectory(_lastMonitorSavePath, _settingsStore.StorageDirectory);

            using SaveFileDialog saveDialog = new()
            {
                Title = "Save Monitor",
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                DefaultExt = "txt",
                AddExtension = true,
                OverwritePrompt = true,
                RestoreDirectory = true,
                InitialDirectory = initialDirectory,
                FileName = BuildDefaultMonitorFileName()
            };

            if (saveDialog.ShowDialog(this) != DialogResult.OK)
            {
                toolStatusMode.Text = "Save monitor canceled.";
                return;
            }

            try
            {
                File.WriteAllText(saveDialog.FileName, txtMonitor.Text, Encoding.UTF8);
                RememberLastPath(ref _lastMonitorSavePath, saveDialog.FileName);
                toolStatusMode.Text = $"Monitor saved: {Path.GetFileName(saveDialog.FileName)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Save Monitor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                toolStatusMode.Text = "Save monitor failed.";
            }
        }

        private static string BuildDefaultMonitorFileName()
        {
            return $"monitor_{DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss", CultureInfo.InvariantCulture)}.txt";
        }
    }
}
