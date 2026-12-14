using System.IO.Ports;
using System.Text;

namespace ESP8266_CmA
{
    public sealed class EspSerialPortService : IDisposable
    {
        private SerialPort? _serialPort;

        public event EventHandler<byte[]>? BytesReceived;
        public event EventHandler<string>? CommunicationError;
        public event EventHandler? PortStateChanged;
        public event EventHandler? RingDetected;

        public bool IsOpen => _serialPort?.IsOpen == true;

        public string? PortName => _serialPort?.PortName;

        public string[] GetPortNames()
        {
            return SerialPort
                .GetPortNames()
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        public void Open(SerialPortSettingsModel settings)
        {
            if (string.IsNullOrWhiteSpace(settings.PortName))
            {
                throw new InvalidOperationException("Select an active serial port.");
            }

            Close();

            SerialPort port = new(settings.PortName, settings.BaudRate, settings.Parity, settings.DataBits, settings.StopBits)
            {
                Handshake = settings.Handshake,
                DtrEnable = settings.DtrEnable,
                RtsEnable = settings.RtsEnable,
                ReadTimeout = settings.ReadTimeout,
                WriteTimeout = settings.WriteTimeout,
                Encoding = Encoding.ASCII
            };

            port.DataReceived += SerialPort_DataReceived;
            port.ErrorReceived += SerialPort_ErrorReceived;
            port.PinChanged += SerialPort_PinChanged;
            port.Open();

            _serialPort = port;
            RaisePortStateChanged();
        }

        public void Close()
        {
            if (_serialPort is null)
            {
                return;
            }

            try
            {
                _serialPort.DataReceived -= SerialPort_DataReceived;
                _serialPort.ErrorReceived -= SerialPort_ErrorReceived;
                _serialPort.PinChanged -= SerialPort_PinChanged;

                if (_serialPort.IsOpen)
                {
                    _serialPort.Close();
                }
            }
            finally
            {
                _serialPort.Dispose();
                _serialPort = null;
                RaisePortStateChanged();
            }
        }

        public void Send(string text)
        {
            if (_serialPort?.IsOpen != true)
            {
                throw new InvalidOperationException("Open a serial port before sending.");
            }

            _serialPort.Write(text);
            RaisePortStateChanged();
        }

        public void Send(byte[] data)
        {
            if (_serialPort?.IsOpen != true)
            {
                throw new InvalidOperationException("Open a serial port before sending.");
            }

            if (data.Length == 0)
            {
                return;
            }

            _serialPort.Write(data, 0, data.Length);
            RaisePortStateChanged();
        }

        public void ApplyOutputSignals(bool dtrEnable, bool rtsEnable)
        {
            if (_serialPort?.IsOpen != true)
            {
                return;
            }

            _serialPort.DtrEnable = dtrEnable;
            _serialPort.RtsEnable = rtsEnable;
            RaisePortStateChanged();
        }

        public SerialSignalSnapshot GetSignalSnapshot()
        {
            if (_serialPort?.IsOpen != true)
            {
                return SerialSignalSnapshot.Empty;
            }

            try
            {
                return new SerialSignalSnapshot(
                    _serialPort.CtsHolding,
                    _serialPort.DsrHolding,
                    _serialPort.CDHolding,
                    _serialPort.DtrEnable,
                    _serialPort.RtsEnable);
            }
            catch
            {
                return SerialSignalSnapshot.Empty;
            }
        }

        public void Dispose()
        {
            Close();
        }

        private void SerialPort_DataReceived(object? sender, SerialDataReceivedEventArgs e)
        {
            if (sender is not SerialPort port)
            {
                return;
            }

            try
            {
                int bytesToRead = port.BytesToRead;
                if (bytesToRead <= 0)
                {
                    return;
                }

                byte[] buffer = new byte[bytesToRead];
                int bytesRead = port.Read(buffer, 0, buffer.Length);
                if (bytesRead > 0)
                {
                    if (bytesRead != buffer.Length)
                    {
                        Array.Resize(ref buffer, bytesRead);
                    }

                    BytesReceived?.Invoke(this, buffer);
                }
            }
            catch (Exception ex)
            {
                CommunicationError?.Invoke(this, ex.Message);
            }
            finally
            {
                RaisePortStateChanged();
            }
        }

        private void SerialPort_ErrorReceived(object? sender, SerialErrorReceivedEventArgs e)
        {
            CommunicationError?.Invoke(this, $"Serial error: {e.EventType}");
            RaisePortStateChanged();
        }

        private void SerialPort_PinChanged(object? sender, SerialPinChangedEventArgs e)
        {
            if (e.EventType == SerialPinChange.Ring)
            {
                RingDetected?.Invoke(this, EventArgs.Empty);
            }

            RaisePortStateChanged();
        }

        private void RaisePortStateChanged()
        {
            PortStateChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
