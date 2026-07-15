using DataClasses;
using PacketTypes;
using SocketConnection;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary> Passed through GameManager to store data between sessions </summary>
public class GameplayData
{
	public GameState GameState;
}

public class GameplayController : MonoBehaviour {
	private GameplayData _gameplayData;

    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private PlayerController playerPrefab;
    [SerializeField] private CharacterBase characterPrefab;

    private Player _localPlayer;
    private PlayerController _player;
    private Dictionary<string, CharacterBase> _playersDict = new Dictionary<string, CharacterBase>();
    private bool _sceneChangeTriggered = false;

    public static GameplayController Instance;

    void Awake()
	{
		if(GameManager.Instance.SceneData == null)
		{
			Debug.LogWarning("Lobby data not loaded");
            _gameplayData = new GameplayData()
            {
                GameState = new GameState()
                {
                    players = new List<Player>()
                    {
                        new Player()
                        {
                            name = "Anon",
                        },
                    },
                }
            };
        }
        else
        {
            _gameplayData = (GameplayData)GameManager.Instance.SceneData;
        }
	}

	void Start()
	{
        _localPlayer = ConnectionManager.PlayerData;
        CheckIfPlayersExist(_gameplayData.GameState.players);

        ConnectionManager.RegisterCallback<GameStatePacket>(Routes.GameUpdate, UpdateGameplay);
        ConnectionManager.RegisterCallback<GameProjectileSpawnPacket>(Routes.GameProjectile, SpawnProjectile);
    }

    void OnDisable()
    {
        ConnectionManager.RemoveCallback<GameStatePacket>(Routes.GameUpdate, UpdateGameplay);
        ConnectionManager.RemoveCallback<GameProjectileSpawnPacket>(Routes.GameProjectile, SpawnProjectile);
    }

    void UpdateGameplay(GameStatePacket packet)
    {
        UpdatePlayers(packet.game.players);
    }

    private void UpdatePlayers(List<Player> players)
    {
        CheckIfPlayersExist(players);
        foreach(var player in players)
        {
            //do not update local player
            if (player.id == ConnectionManager.PlayerData.id) continue;

            _playersDict[player.id].SetAlive(player.alive);
            _playersDict[player.id].SetRigidbodyProperties(player.Position, player.Rotation, player.Velocity);
        }
    }

    /// <summary> Spawn missing players and despawn disconnected </summary>
    private void CheckIfPlayersExist(List<Player> players)
    {
        var playersDict = players.ToDictionary(p => p.id, p => p);
        var playersNotSpawned = players.Where(p => !_playersDict.ContainsKey(p.id));
        var playersNotOnServer = _playersDict.Keys.Where(k => !playersDict.ContainsKey(k)).ToList();

        //Add players that are in server, but not local
        foreach (var player in playersNotSpawned)
        {
            _playersDict[player.id] = SpawnPlayer(player);
        }

        //Remove players that are local, but not in server
        foreach (var player in playersNotOnServer)
        {
            Destroy(_playersDict[player].gameObject);
            _playersDict.Remove(player);
        }
    }

    /// <summary> Spawn missing projectiles and despawn expired </summary>
    private void SpawnProjectile(GameProjectileSpawnPacket packet)
    {
        var projectileGo = Instantiate(projectilePrefab);

        CharacterBase owner;
        if(_playersDict.TryGetValue(packet.projectile.owner, out owner))
        {
            //disable collision with projectile owner
            foreach (var collider in owner.GetComponentsInChildren<Collider>())
            {
                Physics.IgnoreCollision(projectileGo.GetComponent<Collider>(), collider);
            }
        }

        projectileGo.SetProperties(packet.projectile);
    }

    private CharacterBase SpawnPlayer(Player player)
    {
        CharacterBase chara = null;
        if(player.id == _localPlayer.id)
        {
            _player = Instantiate(playerPrefab);
            chara = _player;
            chara.SetPlayer(_localPlayer);
            chara.Rb.position = GetRespawnCoordinates();
        }
        else
        {
            chara = Instantiate(characterPrefab);
            chara.SetPlayer(player);
            chara.SetAlive(player.alive);
            chara.SetRigidbodyProperties(player.Position, player.Rotation, player.Velocity);
        }

        chara.transform.position = player.Position;
        return chara;
    }

    public void ReturnToLobby()
    {
        if (_sceneChangeTriggered) return;
        _sceneChangeTriggered = true;

        if (!ConnectionManager.Connected)
        {
            SceneManager.LoadScene("Lobby");
        }
        else
        {
            ConnectionManager.SendPacket(new EmptyPacket(Routes.GameLeave));
            SceneManager.LoadScene("Lobby");
        }
    }

    public static Vector3 GetRespawnCoordinates()
    {
        return new Vector3(UnityEngine.Random.Range(-22f, 22f), 6, UnityEngine.Random.Range(-22f, 22f));
    }
}
