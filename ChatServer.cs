using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace exam_messenger_29_10_2026
{
    public class ChatServer
    {
        private readonly int _port;
        private TcpListener? _listener;
        private CancellationTokenSource? _cts;
        private readonly ConcurrentDictionary<string, TcpClient> _clients =
            new ConcurrentDictionary<string, TcpClient>(StringComparer.OrdinalIgnoreCase);

        public bool IsRunning => _listener != null;
        public event Action<string>? OnLog;

        public ChatServer(int port = 5000)
        {
            _port = port;
        }

        public void Start()
        {
            if (IsRunning) return;

            _cts = new CancellationTokenSource();
            _listener = new TcpListener(IPAddress.Any, _port);
            _listener.Start();
            OnLog?.Invoke($"Server started on port {_port}.");

            _ = Task.Run(() => AcceptLoopAsync(_cts.Token));
        }

        public void Stop()
        {
            _cts?.Cancel();
            _listener?.Stop();
            _listener = null;

            foreach (var kv in _clients)
            {
                kv.Value.Close();
            }
            _clients.Clear();
            OnLog?.Invoke("Server stopped.");
        }

        private async Task AcceptLoopAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested && _listener != null)
            {
                try
                {
                    TcpClient client = await _listener.AcceptTcpClientAsync(token);
                    _ = Task.Run(() => HandleClientAsync(client, token));
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    OnLog?.Invoke($"Client accept error: {ex.Message}");
                }
            }
        }

        private async Task HandleClientAsync(TcpClient client, CancellationToken token)
        {
            string currentUser = "";
            try
            {
                using NetworkStream stream = client.GetStream();
                using StreamReader reader = new StreamReader(stream, Encoding.UTF8);

                while (!token.IsCancellationRequested && client.Connected)
                {
                    string? line = await reader.ReadLineAsync(token);
                    if (line == null) break;

                    NetworkPacket? packet = JsonSerializer.Deserialize<NetworkPacket>(line);
                    if (packet == null) continue;

                    if (packet.Type == PacketType.Login && !string.IsNullOrWhiteSpace(packet.Sender))
                    {
                        currentUser = packet.Sender.Trim();
                        _clients[currentUser] = client;
                        OnLog?.Invoke($"User online: {currentUser}");
                        continue;
                    }

                    if (!string.IsNullOrWhiteSpace(packet.Target))
                    {
                        if (_clients.TryGetValue(packet.Target.Trim(), out TcpClient? targetClient))
                        {
                            await SendPacketAsync(targetClient, packet);
                        }
                    }
                    else
                    {
                        foreach (var kv in _clients)
                        {
                            if (!kv.Key.Equals(packet.Sender, StringComparison.OrdinalIgnoreCase))
                            {
                                await SendPacketAsync(kv.Value, packet);
                            }
                        }
                    }
                }
            }
            catch
            {

            }
            finally
            {
                if (!string.IsNullOrWhiteSpace(currentUser))
                {
                    _clients.TryRemove(currentUser, out _);
                    OnLog?.Invoke($"User disconnected: {currentUser}");
                }
                client.Close();
            }
        }

        public static async Task SendPacketAsync(TcpClient client, NetworkPacket packet)
        {
            if (!client.Connected) return;
            string json = JsonSerializer.Serialize(packet);
            byte[] bytes = Encoding.UTF8.GetBytes(json + "\n");
            await client.GetStream().WriteAsync(bytes, 0, bytes.Length);
        }
    }
}