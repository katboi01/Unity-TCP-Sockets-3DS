using DataClasses;
using NetworkClasses;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ConnectionManager : Singleton<ConnectionManager> {

    public ServerConfig ServerConfig;
	
    public Player PlayerData;
    public List<DataClasses.Projectile> NewProjectiles = new List<DataClasses.Projectile>();
    public List<DataClasses.Projectile> DestroyedProjectiles = new List<DataClasses.Projectile>();

    public bool Connected;

    public IEnumerator Connect(System.Action<bool> callback)
    {
        yield return Post<ConnectResponse>(ServerConfig.Url + Endpoints.Connect, new ConnectRequest(PlayerData.name), res =>
        {
            Connected = true;
            PlayerData.id = res.data.id;
            Debug.Log("Player ID is " + res.data.id);
            callback(true);
        },
        err =>
        {
            Connected = false;
            Debug.LogError(err);
            callback(false);
        });
    }

    public IEnumerator Disconnect()
    {
        yield return Post<string>(ServerConfig.Url + Endpoints.Disconnect, new DisconnectRequest(PlayerData.id), null, null);
    }

    public static IEnumerator Get(string url, System.Action<string> onSuccess, System.Action<string> onFail = null)
    {
        using (WWW www = new WWW(url))
        {
            yield return www;
            if (www.error != null)
            {
                if(onFail != null)
                {
                    onFail.Invoke(www.error);
                }
            }
            else
            {
                if (onSuccess != null)
                {
                    onSuccess.Invoke(www.text);
                }
            }
        }
    }

    public static IEnumerator Get<ResponseType>(string url, System.Action<ResponseType> onSuccess, System.Action<string> onFail = null)
    {
        yield return Get(url, (res) => onSuccess.Invoke(JsonUtility.FromJson<ResponseType>(res)), onFail);
    }

    public static IEnumerator Post(string url, string data, System.Action<string> onSuccess, System.Action<string> onFail = null)
    {
        var data1 = Encoding.UTF8.GetBytes(data);
        using (WWW www = new WWW(url, data1, new Dictionary<string, string>() { { "Content-Type", "application/json" } }))
        {
            yield return www;
            if (www.error != null)
            {
                if (onFail != null)
                {
                    onFail.Invoke(www.error);
                }
            }
            else
            {
                if (onSuccess != null)
                {
                    onSuccess.Invoke(www.text);
                }
            }
        }
    }

    public static IEnumerator Post<ResponseType>(string url, object data, System.Action<ResponseType> onSuccess, System.Action<string> onFail = null)
    {
        var data1 = JsonUtility.ToJson(data);
        yield return Post(url, data1, (res) => onSuccess.Invoke(JsonUtility.FromJson<ResponseType>(res)), onFail);
    }

    IEnumerator OnApplicationQuit()
    {
        //does not work on the console I think?
        yield return Disconnect();
    }
}
