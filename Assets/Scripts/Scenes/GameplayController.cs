using DataClasses;
using NetworkClasses;
using System;
using System.Collections;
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
    private DateTime _lastResponseTime;
    private PlayerController _player;
    private Dictionary<string, CharacterBase> _playersDict = new Dictionary<string, CharacterBase>();
    private List<Projectile> _projectiles = new List<Projectile>();
    private bool _sceneChangeTriggered = false;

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
                            id = "",
                            name = "Anon",
                        },
                        new Player()
                        {
                            id = "1",
                            name = "Testman",
                        }
                    },
                    projectiles = new List<DataClasses.Projectile>()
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
        _localPlayer = ConnectionManager.Instance.PlayerData;
        CheckIfPlayersExist(_gameplayData.GameState.players);
        UpdateProjectiles(_gameplayData.GameState.projectiles);
		StartCoroutine(UpdateGameplay());
	}

    IEnumerator UpdateGameplay()
    {
        var delay = new WaitForSeconds(1f / 15);
        var baseUrl = ConnectionManager.Instance.ServerConfig.Url;
        
        //send Post requests in a loop - player updates their position and sends requests for creation and deletion of projectiles
        //in response, player receives the state of all objects on the server - players and projectiles, with changes from the request applied
        while (true)
        {
            if (_player == null || !ConnectionManager.Instance.Connected){
                yield return 0;
                continue;
            }

            _localPlayer.position = new float[] { _player.Rb.position.x, _player.Rb.position.y, _player.Rb.position.z };
            _localPlayer.rotation = new float[] { _player.transform.eulerAngles.x, _player.transform.eulerAngles.y, _player.transform.eulerAngles.z };
            _localPlayer.velocity = new float[] { _player.Rb.velocity.x, _player.Rb.velocity.y, _player.Rb.velocity.z };

            var projectilesToAdd = ConnectionManager.Instance.NewProjectiles.ToList();
            var projectilesToRemove = ConnectionManager.Instance.DestroyedProjectiles.ToList();
            var playerData = new GameUpdateRequest(_localPlayer, projectilesToAdd, projectilesToRemove, _gameplayData.GameState.id);
            yield return ConnectionManager.Post<GameUpdateResponse>(baseUrl + Endpoints.GameplayUpdate, playerData, res =>
            {
                //calculating latency, unused
                var serverTime = res.server.Time;
                var timeDiff = serverTime - _lastResponseTime;
                _lastResponseTime = serverTime;

                //projectiles could've been added or destroyed after the request was sent, but before response was received
                ConnectionManager.Instance.NewProjectiles = ConnectionManager.Instance.NewProjectiles.Except(projectilesToAdd).ToList();
                ConnectionManager.Instance.DestroyedProjectiles = ConnectionManager.Instance.DestroyedProjectiles.Except(projectilesToRemove).ToList();

                //update game state
                UpdatePlayers(res.data.players);
                UpdateProjectiles(res.data.projectiles);
            });

            //delay the next request a bit to save bandwidth (optional)
            yield return delay;
        }
    }

    private void UpdatePlayers(List<Player> players)
    {
        CheckIfPlayersExist(players);
        foreach(var player in players)
        {
            //do not update local player
            if (player.id == ConnectionManager.Instance.PlayerData.id) continue;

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
    private void UpdateProjectiles(List<DataClasses.Projectile> projectiles)
    {
        var serverProjectilesDict = projectiles.ToDictionary(p => p.owner + p.id, p => p);
        var localProjectilesDict = _projectiles.ToDictionary(p => p.ProjectileData.owner + p.ProjectileData.id, p => p);

        var projectilesNotSpawned = serverProjectilesDict.Where(p => !localProjectilesDict.ContainsKey(p.Key));
        var projectilesNotOnServer = localProjectilesDict.Where(k => !serverProjectilesDict.ContainsKey(k.Key));

        //spawn projectiles that are in server, but not local
        foreach(var projectile in projectilesNotSpawned)
        {
            var projectileGo = Instantiate(projectilePrefab);
        
            if(projectile.Value.owner == _localPlayer.id)
            {
                //because of delays, the projectile can spawn clipping with player
                Physics.IgnoreCollision(projectileGo.GetComponent<Collider>(), _player.GetComponentInChildren<Collider>());
            }

            projectileGo.SetProperties(projectile.Value);
            _projectiles.Add(projectileGo);
        }

        //remove projectiles that are local, but not in server
        foreach (var projectile in projectilesNotOnServer)
        {
            _projectiles.Remove(projectile.Value);
            Destroy(projectile.Value.gameObject);
        }
    }

    private CharacterBase SpawnPlayer(Player player)
    {
        CharacterBase chara = null;
        if(player.id == _localPlayer.id)
        {
            _player = Instantiate(playerPrefab);
            chara = _player;
            chara.SetPlayer(_localPlayer);
        }
        else
        {
            chara = Instantiate(characterPrefab);
            chara.SetPlayer(player);
            chara.SetRigidbodyProperties(player.Position, player.Rotation, player.Velocity);
        }

        chara.transform.position = player.Position;
        return chara;
    }

    public void ReturnToLobby()
    {
        if (_sceneChangeTriggered) return;
        _sceneChangeTriggered = true;

        if (!ConnectionManager.Instance.Connected)
        {
            SceneManager.LoadScene("Lobby");
        }
        else
        {
            StartCoroutine(ConnectionManager.Post<LobbyResponse>(ConnectionManager.Instance.ServerConfig.Url + Endpoints.LobbyLeave, new LobbyRequest(_localPlayer.id, _gameplayData.GameState.id), res =>
            {
                SceneManager.LoadScene("Lobby");
            }, err =>
            {
                Debug.LogError(err);
                SceneManager.LoadScene("Lobby");
            }));
        }
    }
}
