using DataClasses;
using SocketConnection;
using System.Collections.Generic;

namespace PacketTypes
{
    [System.Serializable]
    public class ChatPacket : SocketPacketBase
    {
        public List<ChatMessage> messages;

        public ChatPacket(string message) : base(Routes.Chat)
        {
            //server will add user name and time
            this.messages = new List<ChatMessage>() { new ChatMessage(message) };
        }
    }
}
