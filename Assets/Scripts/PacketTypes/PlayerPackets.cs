using SocketConnection;

namespace PacketTypes
{
    [System.Serializable]
    public class PlayerUpdatePacket : SocketPacketBase
    {
        public string name;

        public PlayerUpdatePacket(string name) : base(Routes.UpdateCharacter)
        {
            this.name = name;
        }
    }
}
