using DataClasses;
using System.Collections.Generic;

namespace NetworkClasses
{
    [System.Serializable]
    public class GameUpdateRequest
    {
        public Player player;
        public List<DataClasses.Projectile> newProjectiles;
        public List<DataClasses.Projectile> destroyedProjectiles;
        public int gameId;
    
        public GameUpdateRequest(Player player, List<DataClasses.Projectile> newProjectiles, List<DataClasses.Projectile> destroyedProjectiles, int gameId)
        {
            this.player = player;
            this.gameId = gameId;
            this.newProjectiles = newProjectiles;
            this.destroyedProjectiles = destroyedProjectiles;
        }
    }

    [System.Serializable]
    public class GameUpdateResponse : ServerResponse<GameState> {}
}
