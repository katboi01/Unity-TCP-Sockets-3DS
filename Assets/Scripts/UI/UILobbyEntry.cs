using DataClasses;
using UnityEngine;
using UnityEngine.UI;

public class UILobbyEntry : MonoBehaviour {

	[SerializeField] private Text label;
	[SerializeField] private Button button;
    private int _lobbyId;

	public void SetData(GameStateInfo gameStateInfo)
	{
		label.text = "Lobby " + gameStateInfo.id + ": " + gameStateInfo.players + "/" + gameStateInfo.maxPlayers;
		button.interactable = gameStateInfo.players < gameStateInfo.maxPlayers;
		_lobbyId = gameStateInfo.id;
    }

	public void JoinGame()
	{
		LobbyController.Instance.JoinGame(_lobbyId);
	}
}
