namespace SocketConnection
{
    [System.Serializable]
    public class ConnectPacket : SocketPacketBase
    {
        public string id;
        public StatusMessage result;
        public string version;
    }
}
