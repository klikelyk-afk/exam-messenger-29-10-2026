using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace exam_messenger_29_10_2026
{
    public class ChatClient
    {
        private TcpClient? _client;
        private NetworkStream? _stream;
        private CancellationTokenSource? _cts;

        public string Username { get; private set; } = "";
        public bool IsConnected => _client != null && _client.Connected;

        public event Action<NetworkPacket>? OnPacketReceived;
        public event Action<string>? OnStatusChanged;

        public async Task<bool> ConnectAsync(string host, int port, string username)
        {
            try
            {
                Disconnect();
                Username = username;
                _cts = new CancellationTokenSource();

                _client = new TcpClient();
                await _client.ConnectAsync(host, port);
                _stream = _client.GetStream();

                await SendPacketAsync(new NetworkPacket
                {
                    Type = PacketType.Login,
                    Sender = Username
                });

                OnStatusChanged?.Invoke($"Connected to {host}:{port}");
                _ = Task.Run(() => ReceiveLoopAsync(_cts.Token));
                return true;
            }
            catch (Exception ex)
            {
                OnStatusChanged?.Invoke($"No connection to the server: {ex.Message}");
                return false;
            }
        }

        public async Task SendPacketAsync(NetworkPacket packet)
        {
            if (!IsConnected || _stream == null) return;
            string json = JsonSerializer.Serialize(packet);
            byte[] bytes = Encoding.UTF8.GetBytes(json + "\n");
            await _stream.WriteAsync(bytes, 0, bytes.Length);
        }

        private async Task ReceiveLoopAsync(CancellationToken token)
        {
            if (_stream == null) return;
            try
            {
                using StreamReader reader = new StreamReader(_stream, Encoding.UTF8);
                while (!token.IsCancellationRequested && IsConnected)
                {
                    string? line = await reader.ReadLineAsync(token);
                    if (line == null) break;

                    NetworkPacket? packet = JsonSerializer.Deserialize<NetworkPacket>(line);
                    if (packet != null)
                    {
                        OnPacketReceived?.Invoke(packet);
                    }
                }
            }
            catch (OperationCanceledException)
            {

            }
            catch (Exception ex)
            {
                OnStatusChanged?.Invoke($"Connection lost: {ex.Message}");
            }
        }

        public void Disconnect()
        {
            _cts?.Cancel();
            _stream?.Close();
            _client?.Close();
            _stream = null;
            _client = null;
        }
    }
}