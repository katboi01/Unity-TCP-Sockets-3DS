using PacketTypes;
using SocketConnection;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LobbyController : MonoBehaviour {
    public static LobbyController Instance;

    [SerializeField] private InputField playerNameText;
    [SerializeField] private InputField serverAddressText;
    [SerializeField] private Text connectionText;

    private bool _gameLoading;
    private bool _connecting;

    void Awake()
    {
        Instance = this;
    }

	void Start () {
        playerNameText.text = ConnectionManager.PlayerData.name;

        ConnectionManager.RegisterCallback<GameJoinResponse>(Routes.GameJoin, EnterGame);

        playerNameText.text = PlayerPrefs.GetString("Name", "Anon");
        playerNameText.onEndEdit.Invoke(playerNameText.text);
        serverAddressText.text = PlayerPrefs.GetString("IP", "localhost:8082");

        if (ConnectionManager.Connected)
        {
            ConnectionManager.Instance.Disconnect();
        }

        ConnectionManager.OnConnected += OnConnected;
        ConnectionManager.OnDisconnected += OnDisonnected;
        ConnectionManager.OnError += OnError;
    }

    void OnDisable()
    {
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

        var ipSplit = serverAddressText.text.Split(':');
        if(ipSplit.Length != 2)
        {
            throw new Exception("Port must be included in the IP Address 'xxx.xxx.x.x:PORT'");
        }

        ConnectionManager.Instance.Connect(ipSplit[0], int.Parse(ipSplit[1]));
    }

    public void JoinGame()
    {
        if (_gameLoading) return;
        _gameLoading = true;

        Debug.Log("Joining lobby");

        ConnectionManager.SendPacket(new EmptyPacket(Routes.GameJoin));
    }

    private void EnterGame(GameJoinResponse resp)
    {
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

    private void OnConnected()
    {
        _connecting = false;
        Debug.Log("Connected");
        ConnectionManager.SendPacket(new PlayerUpdatePacket(ConnectionManager.PlayerData.name));
        connectionText.text = "Status:\n<color=#00FF00>Connected</color>";
        PlayerPrefs.SetString("Name", playerNameText.text);
        PlayerPrefs.SetString("IP", serverAddressText.text);
        PlayerPrefs.Save();
        JoinGame();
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
