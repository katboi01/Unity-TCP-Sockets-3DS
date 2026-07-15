import net from "net";

const MAX_BUFFER_SIZE = 65536; //3ds default

/*
Data is sent between client and server in length-prefixed packets
Sometimes it can take more than 1 "message" to send the entire packet,
sometimes 1 "message" can contain more than 1 packet. This code handles that.
*/

/** Handle incoming data */
export function receiveClientPacket(socket: net.Socket, onPacket: (packet: any) => void, onError?: (err: Error) => void) {
  let buffer = Buffer.alloc(0);

  socket.on("data", (data: Buffer) => {
    buffer = Buffer.concat([buffer, data]);

    if (buffer.length > MAX_BUFFER_SIZE) {
        onError?.(new Error(`Buffer size too big ${buffer.length}`))
        return;
    }

    while (buffer.length >= 4) {
      const length = buffer.readInt32LE(0);

      if (length <= 0 || length > MAX_BUFFER_SIZE) {
        onError?.(new Error(`Declared packet size was incorrect ${length}`))
        return;
      }

      if (buffer.length < 4 + length) break;

      const jsonBuffer = buffer.subarray(4, 4 + length);
      buffer = buffer.subarray(4 + length);

      try {
        const packet = JSON.parse(jsonBuffer.toString("utf8"));
        onPacket(packet);
      } catch (err) {
        onError?.(err as Error);
      }
    }
  });
}