using System;
using System.Collections.Generic;

namespace exam_messenger_29_10_2026
{
    public enum PacketType
    {
        Register,
        Login,
        AuthResult,
        ContactRequest,
        ContactRequestResponse,
        SyncState,
        DirectMessage,
        GroupMessage,
        CreateGroup
    }

    public class UserAccount
    {
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
    }

    public class ContactItem
    {
        public string Username { get; set; } = "";
        public string Alias { get; set; } = "";

        public string DisplayName => string.IsNullOrWhiteSpace(Alias) ? Username : $"{Alias} ({Username})";
    }

    public class ChatMessage
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Sender { get; set; } = "";
        public string ReceiverOrGroup { get; set; } = "";
        public bool IsGroup { get; set; }
        public string Text { get; set; } = "";
        public string FileName { get; set; } = "";
        public bool IsImage { get; set; }
        public string Base64Data { get; set; } = "";
        public DateTime SentAt { get; set; } = DateTime.Now;
    }

    public class GroupChatInfo
    {
        public string GroupId { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; } = "";
        public List<string> Members { get; set; } = new List<string>();
    }

    public class NetworkPacket
    {
        public PacketType Type { get; set; }
        public string Sender { get; set; } = "";
        public string Target { get; set; } = "";
        public string Payload { get; set; } = "";
        public bool Success { get; set; }
    }
}