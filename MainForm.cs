using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace exam_messenger_29_10_2026
{
    public partial class MainForm : Form
    {
        private readonly string _username;
        private readonly string _host;
        private readonly int _port;

        private readonly ChatServer _server;
        private readonly ChatClient _client = new ChatClient();
        private UserProfileData _profile;

        private string? _activeTargetId;
        private bool _activeIsGroup;
        private ChatMessage? _lastReceivedAttachment;

        public MainForm(string username, string host, int port)
        {
            InitializeComponent();

            _username = username;
            _host = host;
            _port = port;
            _server = new ChatServer(_port);
            _profile = LocalStorage.LoadProfile(_username);

            Text = $"exam-messenger-29-10-2026 — {_username}";
            lblCurrentUser.Text = _username;
            rtbChatHistory.ReadOnly = true;
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;

            BindEvents();
            RefreshLists();

            _ = ConnectToServerAsync();
        }

        private void BindEvents()
        {
            btnToggleServer.Click += btnToggleServer_Click;
            btnSendRequest.Click += btnSendRequest_Click;
            btnAcceptRequest.Click += btnAcceptRequest_Click;
            btnDeclineRequest.Click += btnDeclineRequest_Click;

            lstContacts.SelectedIndexChanged += lstContacts_SelectedIndexChanged;
            btnRenameContact.Click += btnRenameContact_Click;
            btnDeleteContact.Click += btnDeleteContact_Click;

            btnCreateGroup.Click += btnCreateGroup_Click;
            lstGroups.SelectedIndexChanged += lstGroups_SelectedIndexChanged;

            btnSendText.Click += btnSendText_Click;
            btnSendImage.Click += btnSendImage_Click;
            btnSendFile.Click += btnSendFile_Click;
            btnSaveAttachment.Click += btnSaveAttachment_Click;

            _client.OnPacketReceived += HandlePacketReceived;
            _client.OnStatusChanged += status => SafeUi(() => Text = $"exam-messenger-29-10-2026 — {_username} [{status}]");
            _server.OnLog += log => SafeUi(() => AppendSystemLine($"[Сервер] {log}"));
            FormClosing += MainForm_FormClosing;
        }

        private async System.Threading.Tasks.Task ConnectToServerAsync()
        {
            bool ok = await _client.ConnectAsync(_host, _port, _username);
            if (!ok)
            {
                AppendSystemLine("Failed to connect to the server. Click \"Start the server\" or check the host/port.");
            }
        }

        private void btnToggleServer_Click(object? sender, EventArgs e)
        {
            if (!_server.IsRunning)
            {
                _server.Start();
                btnToggleServer.Text = "Stop the server";
                _ = ConnectToServerAsync();
            }
            else
            {
                _server.Stop();
                btnToggleServer.Text = "Start the server";
            }
        }

        private async void btnSendRequest_Click(object? sender, EventArgs e)
        {
            string targetUser = txtRequestUser.Text.Trim();
            if (string.IsNullOrWhiteSpace(targetUser)) return;
            if (targetUser.Equals(_username, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("You cannot send a request to yourself.");
                return;
            }

            await _client.SendPacketAsync(new NetworkPacket
            {
                Type = PacketType.ContactRequest,
                Sender = _username,
                Target = targetUser
            });

            txtRequestUser.Clear();
            AppendSystemLine($"Chat request sent to {targetUser}.");
        }

        private async void btnAcceptRequest_Click(object? sender, EventArgs e)
        {
            if (lstRequests.SelectedItem is not string requester) return;

            if (!_profile.Contacts.Any(c => c.Username.Equals(requester, StringComparison.OrdinalIgnoreCase)))
            {
                _profile.Contacts.Add(new ContactItem { Username = requester });
            }
            _profile.IncomingRequests.Remove(requester);
            LocalStorage.SaveProfile(_profile);
            RefreshLists();

            await _client.SendPacketAsync(new NetworkPacket
            {
                Type = PacketType.ContactRequestResponse,
                Sender = _username,
                Target = requester,
                Success = true
            });
        }

        private void btnDeclineRequest_Click(object? sender, EventArgs e)
        {
            if (lstRequests.SelectedItem is not string requester) return;
            _profile.IncomingRequests.Remove(requester);
            LocalStorage.SaveProfile(_profile);
            RefreshLists();
        }

        private void lstContacts_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstContacts.SelectedItem is ContactItem contact)
            {
                _activeIsGroup = false;
                _activeTargetId = contact.Username;
                lstGroups.ClearSelected();
                txtRenameContact.Text = contact.Alias;
                RenderChatHistory();
            }
        }

        private void btnRenameContact_Click(object? sender, EventArgs e)
        {
            if (lstContacts.SelectedItem is not ContactItem contact) return;
            contact.Alias = txtRenameContact.Text.Trim();
            LocalStorage.SaveProfile(_profile);
            RefreshLists();
        }

        private void btnDeleteContact_Click(object? sender, EventArgs e)
        {
            if (lstContacts.SelectedItem is not ContactItem contact) return;
            _profile.Contacts.Remove(contact);
            if (!_activeIsGroup && _activeTargetId == contact.Username)
            {
                _activeTargetId = null;
                rtbChatHistory.Clear();
            }
            LocalStorage.SaveProfile(_profile);
            RefreshLists();
        }

        private async void btnCreateGroup_Click(object? sender, EventArgs e)
        {
            string title = txtGroupTitle.Text.Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Enter a group chat name.");
                return;
            }

            List<string> members = new List<string> { _username };
            if (lstContacts.SelectedItem is ContactItem selectedContact)
            {
                members.Add(selectedContact.Username);
            }

            GroupChatInfo group = new GroupChatInfo
            {
                Title = title,
                Members = members.Distinct(StringComparer.OrdinalIgnoreCase).ToList()
            };

            _profile.Groups.Add(group);
            LocalStorage.SaveProfile(_profile);
            txtGroupTitle.Clear();
            RefreshLists();

            await _client.SendPacketAsync(new NetworkPacket
            {
                Type = PacketType.CreateGroup,
                Sender = _username,
                Payload = JsonSerializer.Serialize(group)
            });
        }

        private void lstGroups_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstGroups.SelectedItem is GroupChatInfo group)
            {
                _activeIsGroup = true;
                _activeTargetId = group.GroupId;
                lstContacts.ClearSelected();
                RenderChatHistory();
            }
        }

        private async void btnSendText_Click(object? sender, EventArgs e)
        {
            string text = txtMessage.Text.Trim();
            if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(_activeTargetId)) return;

            ChatMessage msg = new ChatMessage
            {
                Sender = _username,
                ReceiverOrGroup = _activeTargetId,
                IsGroup = _activeIsGroup,
                Text = text
            };

            await DispatchMessageAsync(msg);
            txtMessage.Clear();
        }

        private async void btnSendImage_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_activeTargetId))
            {
                MessageBox.Show("Select a contact or group first.");
                return;
            }

            using OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp;*.gif"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            byte[] bytes = File.ReadAllBytes(dialog.FileName);
            using MemoryStream previewMs = new MemoryStream(bytes);
            picPreview.Image = Image.FromStream(previewMs);

            ChatMessage msg = new ChatMessage
            {
                Sender = _username,
                ReceiverOrGroup = _activeTargetId,
                IsGroup = _activeIsGroup,
                Text = $"[Картинка: {Path.GetFileName(dialog.FileName)}]",
                FileName = Path.GetFileName(dialog.FileName),
                IsImage = true,
                Base64Data = Convert.ToBase64String(bytes)
            };

            await DispatchMessageAsync(msg);
        }

        private async void btnSendFile_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_activeTargetId))
            {
                MessageBox.Show("Select a contact or group first.");
                return;
            }

            using OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() != DialogResult.OK) return;

            byte[] bytes = File.ReadAllBytes(dialog.FileName);
            ChatMessage msg = new ChatMessage
            {
                Sender = _username,
                ReceiverOrGroup = _activeTargetId,
                IsGroup = _activeIsGroup,
                Text = $"[Файл: {Path.GetFileName(dialog.FileName)}]",
                FileName = Path.GetFileName(dialog.FileName),
                IsImage = false,
                Base64Data = Convert.ToBase64String(bytes)
            };

            await DispatchMessageAsync(msg);
        }

        private void btnSaveAttachment_Click(object? sender, EventArgs e)
        {
            if (_lastReceivedAttachment == null || string.IsNullOrWhiteSpace(_lastReceivedAttachment.Base64Data))
            {
                MessageBox.Show("No received attachment to save.");
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog
            {
                FileName = string.IsNullOrWhiteSpace(_lastReceivedAttachment.FileName) ? "attachment.bin" : _lastReceivedAttachment.FileName
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            byte[] bytes = Convert.FromBase64String(_lastReceivedAttachment.Base64Data);
            File.WriteAllBytes(dialog.FileName, bytes);
            MessageBox.Show("Файл сохранён.");
        }

        private async System.Threading.Tasks.Task DispatchMessageAsync(ChatMessage msg)
        {
            _profile.Messages.Add(msg);
            LocalStorage.SaveProfile(_profile);
            RenderChatHistory();

            await _client.SendPacketAsync(new NetworkPacket
            {
                Type = msg.IsGroup ? PacketType.GroupMessage : PacketType.DirectMessage,
                Sender = _username,
                Target = msg.IsGroup ? "" : msg.ReceiverOrGroup,
                Payload = JsonSerializer.Serialize(msg)
            });
        }

        private void HandlePacketReceived(NetworkPacket packet)
        {
            SafeUi(() =>
            {
                switch (packet.Type)
                {
                    case PacketType.ContactRequest:
                        if (!_profile.IncomingRequests.Contains(packet.Sender, StringComparer.OrdinalIgnoreCase))
                        {
                            _profile.IncomingRequests.Add(packet.Sender);
                            LocalStorage.SaveProfile(_profile);
                            RefreshLists();
                        }
                        break;

                    case PacketType.ContactRequestResponse:
                        if (packet.Success && !_profile.Contacts.Any(c => c.Username.Equals(packet.Sender, StringComparison.OrdinalIgnoreCase)))
                        {
                            _profile.Contacts.Add(new ContactItem { Username = packet.Sender });
                            LocalStorage.SaveProfile(_profile);
                            RefreshLists();
                        }
                        break;

                    case PacketType.CreateGroup:
                        GroupChatInfo? group = JsonSerializer.Deserialize<GroupChatInfo>(packet.Payload);
                        if (group != null &&
                            group.Members.Any(m => m.Equals(_username, StringComparison.OrdinalIgnoreCase)) &&
                            !_profile.Groups.Any(g => g.GroupId == group.GroupId))
                        {
                            _profile.Groups.Add(group);
                            LocalStorage.SaveProfile(_profile);
                            RefreshLists();
                        }
                        break;

                    case PacketType.DirectMessage:
                    case PacketType.GroupMessage:
                        ChatMessage? msg = JsonSerializer.Deserialize<ChatMessage>(packet.Payload);
                        if (msg == null) break;

                        if (msg.IsGroup)
                        {
                            GroupChatInfo? targetGroup = _profile.Groups.FirstOrDefault(g => g.GroupId == msg.ReceiverOrGroup);
                            if (targetGroup == null || !targetGroup.Members.Any(m => m.Equals(_username, StringComparison.OrdinalIgnoreCase)))
                                break;
                        }
                        else if (!packet.Target.Equals(_username, StringComparison.OrdinalIgnoreCase) &&
                                 !msg.ReceiverOrGroup.Equals(_username, StringComparison.OrdinalIgnoreCase))
                        {
                            break;
                        }

                        _profile.Messages.Add(msg);
                        LocalStorage.SaveProfile(_profile);

                        if (!string.IsNullOrWhiteSpace(msg.Base64Data))
                        {
                            _lastReceivedAttachment = msg;
                            if (msg.IsImage)
                            {
                                using MemoryStream ms = new MemoryStream(Convert.FromBase64String(msg.Base64Data));
                                picPreview.Image = Image.FromStream(ms);
                            }
                        }

                        RenderChatHistory();
                        break;
                }
            });
        }

        private void RefreshLists()
        {
            lstRequests.Items.Clear();
            foreach (string req in _profile.IncomingRequests)
            {
                lstRequests.Items.Add(req);
            }

            lstContacts.DisplayMember = nameof(ContactItem.DisplayName);
            lstContacts.Items.Clear();
            foreach (ContactItem c in _profile.Contacts)
            {
                lstContacts.Items.Add(c);
            }

            lstGroups.DisplayMember = nameof(GroupChatInfo.Title);
            lstGroups.Items.Clear();
            foreach (GroupChatInfo g in _profile.Groups)
            {
                lstGroups.Items.Add(g);
            }
        }

        private void RenderChatHistory()
        {
            rtbChatHistory.Clear();
            if (string.IsNullOrWhiteSpace(_activeTargetId)) return;

            IEnumerable<ChatMessage> filtered = _activeIsGroup
                ? _profile.Messages.Where(m => m.IsGroup && m.ReceiverOrGroup == _activeTargetId)
                : _profile.Messages.Where(m => !m.IsGroup &&
                    ((m.Sender.Equals(_username, StringComparison.OrdinalIgnoreCase) && m.ReceiverOrGroup.Equals(_activeTargetId, StringComparison.OrdinalIgnoreCase)) ||
                     (m.Sender.Equals(_activeTargetId, StringComparison.OrdinalIgnoreCase) && m.ReceiverOrGroup.Equals(_username, StringComparison.OrdinalIgnoreCase))));

            foreach (ChatMessage m in filtered.OrderBy(m => m.SentAt))
            {
                rtbChatHistory.AppendText($"[{m.SentAt:HH:mm}] {m.Sender}: {m.Text}{Environment.NewLine}");
            }
        }

        private void AppendSystemLine(string text)
        {
            rtbChatHistory.AppendText($"* {text}{Environment.NewLine}");
        }

        private void SafeUi(Action action)
        {
            if (IsDisposed) return;
            if (InvokeRequired) BeginInvoke(action);
            else action();
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _client.Disconnect();
            _server.Stop();
        }
    }
}