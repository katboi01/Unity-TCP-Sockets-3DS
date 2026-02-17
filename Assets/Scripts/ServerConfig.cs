using UnityEngine;

[CreateAssetMenu(fileName = "Server Config", menuName = "ScriptableObjects/Server Config")]
public class ServerConfig : ScriptableObject {
	public string Url;
	public float LobbyRefreshDelay = 5;
}
