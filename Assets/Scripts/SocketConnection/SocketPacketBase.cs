using System.Text;
using UnityEngine;

namespace SocketConnection
{
    [System.Serializable]
    public class SocketPacketBase
    {
        public string route;

        /// <summary> empty constructor for receive-only packets </summary>
        public SocketPacketBase() { }

        /// <summary> constructor for packets sent by client </summary>
        public SocketPacketBase(string route) {
            this.route = route;
        }

        public string Json()
        {
            return JsonUtility.ToJson(this);
        }

        public byte[] Bytes()
        {
            return Encoding.UTF8.GetBytes(Json());
        }
    }

    [System.Serializable]
    public class EmptyPacket : SocketPacketBase
    {
        public EmptyPacket(string route) : base(route) { }
    }
}
