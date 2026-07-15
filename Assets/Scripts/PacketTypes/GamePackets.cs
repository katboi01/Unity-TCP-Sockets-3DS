using DataClasses;
using SocketConnection;
using System.Collections.Generic;
using UnityEngine;

namespace PacketTypes
{
    [System.Serializable]
    public class GameUpdatePacket : SocketPacketBase
    {
        public RigidbodyData player;
        public bool alive;
    
        public GameUpdatePacket(Rigidbody playerRigidbody, bool alive) : base(Routes.GameUpdate)
        {
            this.player = new RigidbodyData(playerRigidbody);
            this.alive = alive;
        }
    }

    [System.Serializable]
    public class GameProjectileSpawnPacket : SocketPacketBase
    {
        public DataClasses.Projectile projectile;

        public GameProjectileSpawnPacket(DataClasses.Projectile projectile) : base(Routes.GameProjectile)
        {
            this.projectile = projectile;
        }
    }

    [System.Serializable]
    public class GameStatePacket : SocketPacketBase
    {
        public GameState game;
    }

    [System.Serializable]
    public class GameJoinResponse : SocketPacketBase
    {
        public GameState game;
    }
}
