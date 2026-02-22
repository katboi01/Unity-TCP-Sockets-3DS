using SocketConnection;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DisconnectScreen : MonoBehaviour {
	[SerializeField] private GameObject upperCanvas;
	[SerializeField] private GameObject lowerCanvas;

    void Awake () {
		ConnectionManager.OnDisconnected += Show;
	}

	void OnDestroy()
    {
        ConnectionManager.OnDisconnected -= Show;
    }

	void Show(DisconnectReason reason)
	{
		upperCanvas.SetActive(true);
        lowerCanvas.SetActive(true);

        StartCoroutine(ChangeSceneWithDelay("Lobby", 3));
	}

	private IEnumerator ChangeSceneWithDelay(string targetScene, float delay)
	{
		yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(targetScene);
    }
}
