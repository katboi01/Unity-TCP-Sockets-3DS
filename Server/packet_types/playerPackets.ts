import { Routes } from "../routes";
import { PacketBase } from "./packetBase";

export class PlayerUpdatePacket extends PacketBase{
    constructor(public name: string){
        super(Routes.UpdateCharacter)
    }
}