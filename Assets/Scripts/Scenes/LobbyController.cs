using PacketTypes;
using SocketConnection;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LobbyController : MonoBehaviour {
    public static LobbyController Instance;

    [SerializeField] private InputField playerNameText;
    [SerializeField] private Text connectionText;
    [SerializeField] private ScrollRect lobbyEntriesContainer;
    [SerializeField] private LobbyEntry lobbyEntryPrefab;

    private bool _gameLoading;
    private bool _connecting;
    private List<LobbyEntry> _lobbyEntries = new List<LobbyEntry>();

    void Awake()
    {
        Instance = this;
    }

	void Start () {
        playerNameText.text = ConnectionManager.PlayerData.name;

        ConnectionManager.RegisterCallback<GameListPacket>(Routes.Games, UpdateGamesList);
        ConnectionManager.RegisterCallback<GameJoinResponse>(Routes.GameJoin, EnterGame);

        if (ConnectionManager.Connected)
        {
            connectionText.text = "Status:\n<color=#00FF00>Connected</color>";
            ConnectionManager.SendPacket(new SocketPacketBase(Routes.Games));
        }

        ConnectionManager.OnConnected += OnConnected;
        ConnectionManager.OnDisconnected += OnDisonnected;
        ConnectionManager.OnError += OnError;
    }

    void OnDisable()
    {
        ConnectionManager.RemoveCallback<GameListPacket>(Routes.Games, UpdateGamesList);
        ConnectionManager.RemoveCallback<GameJoinResponse>(Routes.GameJoin, EnterGame);

        ConnectionManager.OnConnected -= OnConnected;
        ConnectionManager.OnDisconnected -= OnDisonnected;
        ConnectionManager.OnError -= OnError;
    }

    /// <summary> called from UI button </summary>
    public void Connect()
    {
        if (_connecting || ConnectionManager.Connected) return;
        _connecting = true;
        connectionText.text = "Status:\n<color=#FFFF00>Connecting</color>";

        ConnectionManager.Instance.Connect();
    }

    public void JoinGame(int lobby)
    {
        if (_gameLoading) return;
        _gameLoading = true;

        Debug.Log("Joining lobby " + lobby);

        ConnectionManager.SendPacket(new GameJoinRequest(lobby));
    }

    private void EnterGame(GameJoinResponse resp)
    {
        if (resp.message != StatusMessage.Success)
        {
            Debug.LogError(resp.message);
            _gameLoading = false;
            return;
        }

        GameManager.Instance.SceneData = new GameplayData()
        {
            GameState = resp.game
        };

        SceneManager.LoadSceneAsync("Game");
    }

    /// <summary> called from Input Field </summary>
    public void UpdatePlayerName(string name)
    {
        ConnectionManager.PlayerData.name = name;
        if (ConnectionManager.Connected)
        {
            ConnectionManager.SendPacket(new PlayerUpdatePacket(name));
        }
    }

    private void UpdateGamesList(GameListPacket data)
    {
        for (int i = 0; i < data.games.Count || i < _lobbyEntries.Count; i++)
        {
            if (i < data.games.Count)
            {
                if (i >= _lobbyEntries.Count)
                {
                    _lobbyEntries.Add(Instantiate(lobbyEntryPrefab, lobbyEntriesContainer.content));
                }
                _lobbyEntries[i].gameObject.SetActive(true);
                _lobbyEntries[i].SetData(data.games[i]);
            }
            else
            {
                _lobbyEntries[i].gameObject.SetActive(false);
            }
        }
    }

    private void OnConnected()
    {
        _connecting = false;
        Debug.Log("Connected");
        ConnectionManager.SendPacket(new PlayerUpdatePacket(ConnectionManager.PlayerData.name));
        ConnectionManager.SendPacket(new SocketPacketBase(Routes.Games));
        connectionText.text = "Status:\n<color=#00FF00>Connected</color>";
    }

    private void OnDisonnected(DisconnectReason reason)
    {
        _connecting = false;
        Debug.Log("Disconnected");
        connectionText.text = "Status:\n<color=#FF0000>Disconnected</color>";
    }

    private void OnError(Exception ex)
    {
        _connecting = false;
        Debug.Log(ex);
        connectionText.text = "Status:\n<color=#FF0000>Error</color>";
    }
}
