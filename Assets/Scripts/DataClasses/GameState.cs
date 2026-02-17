using System.Collections.Generic;

namespace DataClasses
{
    [System.Serializable]
    public class GameState
    {
        public int id;
        public int maxPlayers;
        public List<Player> players;
        public List<Projectile> projectiles;
    }

    [System.Serializable]
    public class GameStateInfo
    {
        public int id;
        public int players;
        public int maxPlayers;
    }
}
