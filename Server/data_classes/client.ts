import net from "net";
import { Player } from "./player";

export class Client{
  timeout: NodeJS.Timeout

  constructor(public id : string, public socket: net.Socket, public player: Player){}
};