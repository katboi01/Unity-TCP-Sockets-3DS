import net from "net";
import { clients } from ".";
import { PacketBase } from "./packet_types/packetBase";

/** Send a message to all connected clients
 *
 * If `excludeId` is specified, send to all clients except the client with that ID
 */
export function broadcast(message: PacketBase, excludeId?: string) {
  //limit number precision in json to reduce packet size
  const data = JSON.stringify(message, floatPrecisionReplacer(5));

  for (const { id, socket } of clients.values()) {
    if (id !== excludeId) {
      send(socket, data);
    }
  }
}

/**Send a message to a single socket*/
export function send(socket: net.Socket, message: any) {
  const json = (typeof message === 'string') ? message : JSON.stringify(message);
  const payload = Buffer.from(json)

  const packet = Buffer.allocUnsafe(4 + payload.length);
  packet.writeInt32LE(payload.length, 0);
  payload.copy(packet, 4);

  socket.write(packet);
}

/**Reduces precision of numbers*/
function floatPrecisionReplacer(precision: number) {
  return function (key, value) {
    if (typeof value === 'number') {
      return parseFloat(value.toFixed(precision));
    }
    else {
      return value;
    }
  }
}