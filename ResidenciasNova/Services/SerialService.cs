using System;
using System.IO.Ports;
using System.Threading;

namespace ResidenciasNova.Services
{
    public class SerialService
    {
        private static SerialService? _instance;
        public static SerialService Instance => _instance ??= new SerialService();

        private SerialPort? _serialPort;
        public event Action<string>? DataReceived;
        public event Action<string>? ConnectionStatusChanged;

        public bool IsConnected => _serialPort != null && _serialPort.IsOpen;
        public string CurrentPort => _serialPort?.PortName ?? "";

        private SerialService() { }

        public void Connect(string portName, int baudRate = 9600, bool dtrEnable = true)
        {
            if (IsConnected)
            {
                // Si ya estamos conectados con la misma configuración, no hacemos nada (o podríamos reconectar si cambian params)
                // Para simplificar, si el puerto es el mismo, asumimos que está bien, si no, desconectamos.
                if (_serialPort!.PortName == portName)
                {
                    // Podríamos verificar si baudRate cambió, pero por ahora simplificamos.
                    return;
                }
                Disconnect();
            }

            try
            {
                _serialPort = new SerialPort(portName, baudRate)
                {
                    NewLine = "\n",
                    DtrEnable = dtrEnable
                };
                _serialPort.DataReceived += OnSerialDataReceived;
                _serialPort.Open();

                ConnectionStatusChanged?.Invoke($"Conectado a {portName} ({baudRate} bauds)");
            }
            catch (Exception ex)
            {
                ConnectionStatusChanged?.Invoke($"Error al conectar: {ex.Message}");
                throw;
            }
        }

        public void Disconnect()
        {
            if (_serialPort != null)
            {
                try
                {
                    _serialPort.DataReceived -= OnSerialDataReceived;
                    if (_serialPort.IsOpen) _serialPort.Close();
                    _serialPort.Dispose();
                }
                catch { /* Ignorar errores al cerrar */ }

                _serialPort = null;
                ConnectionStatusChanged?.Invoke("Desconectado");
            }
        }

        public void SendCommand(string command)
        {
            if (IsConnected && _serialPort != null)
            {
                _serialPort.WriteLine(command);
            }
            else
            {
                throw new InvalidOperationException("No hay conexión serial establecida.");
            }
        }

        private void OnSerialDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (_serialPort == null || !_serialPort.IsOpen) return;

            try
            {
                // Leer línea por línea
                string line = _serialPort.ReadLine().Trim();
                if (!string.IsNullOrEmpty(line))
                {
                    DataReceived?.Invoke(line);
                }
            }
            catch (Exception)
            {
                // Errores de lectura (timeout, desconexión forzada, etc.)
            }
        }
    }
}
