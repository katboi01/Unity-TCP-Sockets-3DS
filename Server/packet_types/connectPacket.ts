import { StatusMessage } from "../data_classes/status_messages";
import { Routes } from "../routes";
import { PacketBase } from "./packetBase";

export class ConnectPacket extends PacketBase{
    id: string = ""

    constructor(userId: string, public result: StatusMessage, public version: string){
        super(Routes.Connect)
        this.id = userId
    }
}