export class Player{
    position: number[] = [0,0,0]
    rotation: number[] = [0,0,0]
    velocity: number[] = [0,0,0]

    constructor(public id: string, public name: string, public alive = true){}
}