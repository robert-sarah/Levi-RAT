using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Quasar.Client.Networking
{
    /// <summary>
    /// Gère la connexion à un téléphone via IP
    /// </summary>
    public class PhoneConnection : IDisposable
    {
        private TcpClient _tcpClient;
        private NetworkStream _stream;
        private string _phoneIp;
        private int _phonePort;
        private bool _connected;
        private readonly object _lock = new object();

        public bool IsConnected
        {
            get
            {
                lock (_lock)
                {
                    return _connected && _tcpClient != null && _tcpClient.Connected;
                }
            }
        }

        public event EventHandler<bool> ConnectionStateChanged;

        public async Task<bool> ConnectAsync(string ipAddress, int port)
        {
            try
            {
                lock (_lock)
                {
                    _phoneIp = ipAddress;
                    _phonePort = port;
                }

                _tcpClient = new TcpClient();
                await _tcpClient.ConnectAsync(ipAddress, port);
                
                if (_tcpClient.Connected)
                {
                    _stream = _tcpClient.GetStream();
                    lock (_lock)
                    {
                        _connected = true;
                    }
                    ConnectionStateChanged?.Invoke(this, true);
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur connexion téléphone: {ex.Message}");
                Disconnect();
            }
            return false;
        }

        public async Task<string> SendCommandAsync(string command)
        {
            if (!IsConnected)
                return null;

            try
            {
                byte[] data = Encoding.UTF8.GetBytes(command + "\n");
                await _stream.WriteAsync(data, 0, data.Length);
                await _stream.FlushAsync();

                byte[] buffer = new byte[4096];
                int bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length);
                return Encoding.UTF8.GetString(buffer, 0, bytesRead);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur envoi commande: {ex.Message}");
                Disconnect();
                return null;
            }
        }

        public async Task<byte[]> SendCommandBinaryAsync(string command)
        {
            if (!IsConnected)
                return null;

            try
            {
                byte[] cmdData = Encoding.UTF8.GetBytes(command + "\n");
                await _stream.WriteAsync(cmdData, 0, cmdData.Length);
                await _stream.FlushAsync();

                // Lire la taille des données
                byte[] sizeBuffer = new byte[4];
                int bytesRead = 0;
                while (bytesRead < 4)
                {
                    int read = await _stream.ReadAsync(sizeBuffer, bytesRead, 4 - bytesRead);
                    if (read == 0) return null;
                    bytesRead += read;
                }

                int dataSize = BitConverter.ToInt32(sizeBuffer, 0);
                byte[] data = new byte[dataSize];
                bytesRead = 0;

                while (bytesRead < dataSize)
                {
                    int read = await _stream.ReadAsync(data, bytesRead, dataSize - bytesRead);
                    if (read == 0) return null;
                    bytesRead += read;
                }

                return data;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur envoi commande binaire: {ex.Message}");
                Disconnect();
                return null;
            }
        }

        public void Disconnect()
        {
            lock (_lock)
            {
                _connected = false;
                _stream?.Close();
                _stream?.Dispose();
                _tcpClient?.Close();
                _tcpClient?.Dispose();
                _stream = null;
                _tcpClient = null;
            }
            ConnectionStateChanged?.Invoke(this, false);
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}

