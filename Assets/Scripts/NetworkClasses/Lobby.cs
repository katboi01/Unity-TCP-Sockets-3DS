using DataClasses;

namespace NetworkClasses
{
    [System.Serializable]
    public class LobbyRequest
    {
        public string playerId;
        public int lobbyId;

        public LobbyRequest(string playerId, int lobbyId)
        {
            this.playerId = playerId;
            this.lobbyId = lobbyId;
        }
    }

    [System.Serializable]
    public class LobbyResponse
    {
        public StatusMessage status;
        public GameState lobby;
    }
}
