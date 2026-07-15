import { Player } from "../data_classes/player"
import { Projectile } from "../data_classes/projectile"
import { Game } from "../game"
import { Routes } from "../routes"
import { PacketBase } from "./packetBase"

export class GameUpdatePacket extends PacketBase{
    player: Player
    alive: boolean
}

export class GameProjectileSpawnPacket extends PacketBase{
    projectile: Projectile
}

export class GameStatePacket extends PacketBase{
    constructor(public game: Game){
        super(Routes.GameUpdate)
        delete(game.maxPlayers)
        delete(game.name)
    }
}

export class GameJoinResponse extends PacketBase{
    constructor(public game: Game | undefined){
        super(Routes.GameJoin)
    }
}