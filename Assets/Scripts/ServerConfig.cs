using System.Net;
using UnityEngine;

[CreateAssetMenu(fileName = "Server Config", menuName = "ScriptableObjects/Server Config")]
public class ServerConfig : ScriptableObject {
	[Tooltip("Leave empty to retrieve IP from URL")]
	public string IP;
	public ushort Port;
	public string Url;
}
