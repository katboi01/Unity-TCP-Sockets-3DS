using DataClasses;
using NetworkClasses;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LobbyController : MonoBehaviour {
    public static LobbyController Instance;

    [SerializeField] private Text connectionText;
    [SerializeField] private ScrollRect lobbyEntriesContainer;
    [SerializeField] private UILobbyEntry lobbyEntryPrefab;

    private bool _gameLoading;
    private bool _connecting;
    private ServerConfig _serverConfig;
    private List<UILobbyEntry> _lobbyEntries = new List<UILobbyEntry>();

    void Awake()
    {
        Instance = this;
    }

	void Start () {
        _serverConfig = ConnectionManager.Instance.ServerConfig;
        StartCoroutine(UpdateLobbies());
	}

	IEnumerator UpdateLobbies()
	{
		var delay = new WaitForSeconds(_serverConfig.LobbyRefreshDelay);

        while (!ConnectionManager.Instance.Connected)
        {
            yield return 0;
        }

        while (true)
		{
            //check for lobby changes every few seconds
            yield return GetGamesList();
			yield return delay;
		}
	}

    IEnumerator GetGamesList()
    {
        yield return ConnectionManager.Get<ServerResponse<List<GameStateInfo>>>(_serverConfig.Url + Endpoints.Lobbies, lobbies =>
        {
            for (int i = 0; i < lobbies.data.Count || i < _lobbyEntries.Count; i++)
            {
                if(i < lobbies.data.Count)
                {
                    if(i >= _lobbyEntries.Count)
                    {
                        _lobbyEntries.Add(Instantiate(lobbyEntryPrefab, lobbyEntriesContainer.content));
                    }
                    _lobbyEntries[i].gameObject.SetActive(true);
                    _lobbyEntries[i].SetData(lobbies.data[i]);
                }
                else
                {
                    _lobbyEntries[i].gameObject.SetActive(false);
                }
            }
        });
    }

    /// <summary> called from UI button </summary>
    public void Connect()
    {
        if (_connecting) return;
        _connecting = true;
        connectionText.text = "Status:\n<color=#FFFF00>Connecting</color>";
        
        StartCoroutine(ConnectionManager.Instance.Connect(result =>
        {
            if (result)
            {
                connectionText.text = "Status:\n<color=#00FF00>Connected</color>";
            }
            else
            {
                connectionText.text = "Status:\n<color=#FF0000>Error</color>";
            }
            _connecting = false;
        }));
    }

    public void JoinGame(int lobby)
    {
        if (_gameLoading) return;
        _gameLoading = true;

        Debug.Log("Joining lobby " + lobby);

        var request = new LobbyRequest(ConnectionManager.Instance.PlayerData.id, lobby);

        StartCoroutine(ConnectionManager.Post<LobbyResponse>(_serverConfig.Url + Endpoints.LobbyJoin, request, res =>
        {
            if (res.status != StatusMessage.Success)
            {
                Debug.LogError(res.status);
                _gameLoading = false;
                return;
            }

            GameManager.Instance.SceneData = new GameplayData()
            {
                GameState = res.lobby
            };

            var load = SceneManager.LoadSceneAsync("Game");
        }, err =>
        {
            Debug.LogError(err);
        }));
    }

    /// <summary> called from Input Field </summary>
    public void UpdatePlayerName(string name)
    {
        ConnectionManager.Instance.PlayerData.name = name;
    }
}
