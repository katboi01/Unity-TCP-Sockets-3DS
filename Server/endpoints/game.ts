import { RouteHandler } from "..";
import { Client } from "../data_classes/client";
import { game } from "../index";
import { GameJoinResponse, GameProjectileSpawnPacket, GameUpdatePacket } from "../packet_types/gamePackets";
import { PacketBase } from "../packet_types/packetBase";
import { Routes } from "../routes";
import { broadcast, send } from "../socketUtility";

export function registerGameEndpoints(routes: Map<string, RouteHandler>) {
    routes.set(Routes.GameJoin, join)
    routes.set(Routes.GameUpdate, update)
    routes.set(Routes.GameLeave, leave)
    routes.set(Routes.GameProjectile, onProjectileSpawn)
}

function join(client: Client, data: PacketBase) {
    game.addPlayer(client.player)
    send(client.socket, new GameJoinResponse(game))
}

function update(client: Client, data: GameUpdatePacket) {
    const player = client.player
    player.alive = data.alive
    player.position = data.player.position;
    player.rotation = data.player.rotation
    player.velocity = data.player.velocity;
}

function onProjectileSpawn(client: Client, data: GameProjectileSpawnPacket) {
    broadcast(data)
}

function leave(client: Client, data: PacketBase) {
    game.removePlayer(client.player)
}