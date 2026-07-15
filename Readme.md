# Unity for 3DS client-server multiplayer example project

Example project composed of a Unity 5.6.6f2 client compatible with N3DS consoles, and Typescript 5.9.3 socket-based server that facilitates real-time multiplayer using client-server model. 

## Client

Includes a "Lobby" scene where player can input server IP and their display name, and a "Game" scene where players control rigidbody-based tanks and shoot projectiles.

When changing Company/Product name, it's important to re-generate the Internet Key using the `GetInternetKey.cs` script and fill it in Player Settings to enable internet access on non-development builds.

## Server

Use `ts-node index.ts` to run the server after installing all dependencies. Server update frequency, max player count, and player timeout can be configured in `index.ts`.