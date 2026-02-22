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
    
        public GameUpdatePacket(Rigidbody playerRigidbody) : base(Routes.GameUpdate)
        {
            this.player = new RigidbodyData(playerRigidbody);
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
    public class GameListPacket : SocketPacketBase
    {
        public List<GameStateInfo> games;
    }

    [System.Serializable]
    public class GameStatePacket : SocketPacketBase
    {
        public GameState game;
    }

    [System.Serializable]
    public class GameJoinRequest : SocketPacketBase
    {
        public int id;
    
        public GameJoinRequest(int id) : base(Routes.GameJoin)
        {
            this.id = id;
        }
    }

    [System.Serializable]
    public class GameJoinResponse : SocketPacketBase
    {
        public StatusMessage message;
        public GameState game;
    }
}
