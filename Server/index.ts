import net from "net";
import { randomUUID } from "crypto";
import { ConnectPacket } from "./packet_types/connectPacket";
import { Client } from "./data_classes/client"
import { Player } from "./data_classes/player";
import { registerPlayerEndpoints } from "./endpoints/player";
import { broadcast, send } from "./socketUtility";
import { registerGameEndpoints } from "./endpoints/game";
import { GameStatePacket } from "./packet_types/gamePackets";
import { receiveClientPacket } from "./packetStream";
import { PacketBase } from "./packet_types/packetBase";
import { Game } from "./game";
import { StatusMessage } from "./data_classes/status_messages";

const VERSION = "0.0.4"
const HOST = "0.0.0.0"
const PORT = 8082
const MAX_CLIENTS = 4;
const TIMEOUT = 15 * 1000; //15 sec
const FRAME_TIME = 1000 / 30 //30fps server update

//type for 
export type RouteHandler<T extends PacketBase = PacketBase> = (client: Client, data: T) => void;

//map of all connected socket users
//(export means it's accessible from other scripts)
export const clients = new Map<string, Client>()

//rooms for broadcasting, to separate game lobbies
export const rooms: Map<string, Client[]> = new Map()

//the server
export const game = new Game("My Server", MAX_CLIENTS)

//every packet comes with a route string
//this map maps the route to a function that handles it
const routes: Map<string, RouteHandler> = new Map()

//I split the endpoints into classes
registerPlayerEndpoints(routes)
registerGameEndpoints(routes)

//this code is run for every client that joins the server
const server = net.createServer((socket) => {
  if (clients.size >= MAX_CLIENTS) {
    //refuse connection if there are too many players
    send(socket, new ConnectPacket("", StatusMessage.LobbyFull, VERSION))
    socket.end();
    return;
  }

  const id = randomUUID().split('-')[0];

  const player = new Player(id, "Anon")
  const client = new Client(id, socket, player);
  clients.set(id, client);
  resetTimeout(client)

  console.log("Player connected:", id);

  //connect data handler for incoming client packets
  receiveClientPacket(socket, packet => {
    resetTimeout(client)
    const func = routes.get(packet.route);
    if (!func) {
      console.warn(`Route not found: ${packet.route}`);
      return;
    }

    try {
      func.call(this, client, packet);
    } catch (err) {
      socket.emit("error", err);
    }
  }, err => {
    socket.emit("error", err);
  })

  //send user connection confirmation
  send(socket, new ConnectPacket(id, StatusMessage.Success, VERSION))

  //both "close" and "error" can be signals of a client leaving
  socket.on("close", () => {
    console.log("Player disconnected:", id);
    cleanup(client)
  });

  socket.on("error", (err) => {
    //treat interrupted connection as a client leaving
    if ("code" in err && err.code === "ECONNRESET") {
      console.log(`Player ${id} closed connection`);
      cleanup(client)
      return;
    }

    //disconnect client in case of socket error
    console.error(`Socket error for client ${client.id}: `, err);
    cleanup(client)
  });
});

server.listen(PORT, HOST, () => {
  console.log(`Game server running at tcp://${HOST}:${PORT}`);
});

/**Remove client from the server*/
function cleanup(client: Client) {
  //client may have already been removed
  if (!clients.has(client.id)) return

  game.removePlayer(client.player)
  clients.delete(client.id);
  client.socket.end();
  client.socket.destroy();
}

/**Restart client disconnection timer*/
function resetTimeout(client: Client) {
  clearTimeout(client.timeout);

  client.timeout = setTimeout(() => {
    console.log(`Player ${client.id} connection timed out`);
    cleanup(client)
  }, TIMEOUT);
}

//send updates to clients for every running game
setInterval(() => {
  if (game.players.length == 0) return
  var packet = new GameStatePacket(game)
  broadcast(packet)
}, FRAME_TIME);