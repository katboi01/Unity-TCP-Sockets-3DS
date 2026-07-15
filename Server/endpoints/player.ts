import { PlayerUpdatePacket } from "../packet_types/playerPackets";
import { Routes } from "../routes";
import { Client } from "../data_classes/client";
import { RouteHandler } from "..";

export function registerPlayerEndpoints(routes: Map<string, RouteHandler>) {
    routes.set(Routes.UpdateCharacter, updateCharacter)
}

function updateCharacter(client: Client, data: PlayerUpdatePacket) {
    client.player.name = data.name
    console.log(`[${client.id}] name is now "${client.player.name}"`)
}