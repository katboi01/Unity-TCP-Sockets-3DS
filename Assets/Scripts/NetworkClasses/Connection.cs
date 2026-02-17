using DataClasses;

namespace NetworkClasses
{
    [System.Serializable]
    public class ConnectRequest
    {
        public string name;

        public ConnectRequest(string name)
        {
            this.name = name;
        }
    }

    [System.Serializable]
    public class ConnectResponse : ServerResponse<Player> { }

    [System.Serializable]
    public class DisconnectRequest
    {
        public string id;

        public DisconnectRequest(string id)
        {
            this.id = id;
        }
    }
}
