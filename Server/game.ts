import { Player } from "./data_classes/player"
import { removeFrom } from "./functions"

export class Game{
    players : Player[] = []

    constructor(public name: string, public maxPlayers: number){}
    
    addPlayer(player: Player){
        this.players.push(player)
    }

    removePlayer(player: Player){
        removeFrom(this.players, player)
    }
}