namespace SocketConnection
{
    [System.Serializable]
    public class ConnectPacket : SocketPacketBase
    {
        public string id;
        public string message;
        public string version;
    }
}
