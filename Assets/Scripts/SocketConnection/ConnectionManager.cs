using DataClasses;
//UMTD is used to call events from a background thread in Unity main thread
//they cannot access objects in the scene otherwise
using PimDeWitte.UnityMainThreadDispatcher;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;

namespace SocketConnection
{
    public enum DisconnectReason
    {
        Disconnected,
        Error
    }

    public class ConnectionManager : MonoBehaviour
    {

        [SerializeField] private ServerConfig serverConfig;

        public static Player PlayerData { get; private set; }

        /// <summary> Sent when the TCP client receives a connection confirmation from the server </summary>
        public static Action OnConnected;
        /// <summary> Sent if an error occurs while connecting to the server </summary>
        public static Action OnConnectionFail;
        /// <summary> Sent if there is a critical error in the TCP Listener thread and the connection is broken </summary>
        public static Action<DisconnectReason> OnDisconnected;
        /// <summary> Sent if there is an error when reading a packet </summary>
        public static Action<Exception> OnError;

        /// <summary> Holds references to functions that get called when a message is received </summary>
        private static readonly Dictionary<string, UnityEvent<string>> routes = new Dictionary<string, UnityEvent<string>>();

        /// <summary> Functions have to be wrapped to be callable from a thread. This dict maps original functions to their wrapped versions </summary>
        private static readonly Dictionary<object, UnityAction<string>> _actionMap = new Dictionary<object, UnityAction<string>>();

        private Thread _clientReceiveThread;
        private TcpClient _socketConnection;
        private readonly int BufferSize = 65536;

        public static ConnectionManager Instance;

        private class StringEvent : UnityEvent<string> { }

        public static bool Connected
        {
            get
            {
                if (Instance._socketConnection == null)
                {
                    return false;
                }
                return Instance._socketConnection.Connected;
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this.gameObject);
                return;
            }

            PlayerData = new Player() { name = "Anon" };
            Instance = this;
            transform.parent = null;
            DontDestroyOnLoad(this);
        }

        private void Start()
        {
            UnityEngine.N3DS.Account.Init(BufferSize);
            UnityEngine.N3DS.HTTP.Init();
            UnityEngine.N3DS.AccessPoint.Connect();
            RegisterCallback<ConnectPacket>(Routes.Connect, OnConnection);
        }

        /// <summary> Starts a background thread that connects to IP and Port from ServerConfig. Actions are called upon connecting/disconnecting </summary>
        public void Connect()
        {
            if (Connected) return;

            try
            {
                if (serverConfig == null)
                {
                    throw new Exception("Server Config scriptable object is not set");
                }

                string ip = serverConfig.IP;
                if (string.IsNullOrEmpty(serverConfig.IP))
                {
                    if (string.IsNullOrEmpty(serverConfig.Url))
                    {
                        throw new Exception("Server IP and URL are missing. One is required!");
                    }

                    if (string.IsNullOrEmpty(ip = GetIPFromURL(serverConfig.Url)))
                    {
                        throw new Exception("Server IP could not be retrieved from the url");
                    }
                }

                _clientReceiveThread = new Thread(() => Listen(ip, serverConfig.Port));
                _clientReceiveThread.IsBackground = true;
                _clientReceiveThread.Start();
            }
            catch (Exception e)
            {
                Debug.LogError("[ConnectionManager] Error occured while connecting: " + e);
                if (OnConnectionFail != null)
                {
                    UnityMainThreadDispatcher.Instance().Enqueue(() => OnConnectionFail.Invoke());
                }
            }
        }

        /// <summary> Runs in a background thread. Listens for incomming data. </summary>
        private void Listen(string ip, int port)
        {
            try
            {
                _socketConnection = new TcpClient(ip, port);
                NetworkStream stream = _socketConnection.GetStream();

                while (true)
                {
                    byte[] buffer = new byte[4];

                    if (!ReadStream(stream, buffer, 4))
                        break;

                    int messageLength = BitConverter.ToInt32(buffer, 0);

                    if (messageLength <= 0 || messageLength > BufferSize)
                    {
                        Debug.LogError("Invalid packet size.");
                        break;
                    }

                    buffer = new byte[messageLength];

                    if (!ReadStream(stream, buffer, messageLength))
                        break;

                    string json = Encoding.UTF8.GetString(buffer);

                    try
                    {
                        var packet = JsonUtility.FromJson<SocketPacketBase>(json);
                        InvokeRoute(packet.route, json);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError("[ConnectionManager] Failed to parse message: " + json + "\n" + ex);
                        if (OnError != null)
                        {
                            UnityMainThreadDispatcher.Instance().Enqueue(() => OnError.Invoke(ex));
                        }
                    }
                }
                Debug.Log("Connection closed.");
                UnityMainThreadDispatcher.Instance().Enqueue(() => OnDisconnected.Invoke(DisconnectReason.Disconnected));
            }
            catch (IOException)
            {
                Debug.Log("Server disconnected (IOException)");
                UnityMainThreadDispatcher.Instance().Enqueue(() => OnDisconnected.Invoke(DisconnectReason.Error));
            }
            catch (SocketException)
            {
                Debug.Log("Server disconnected (SocketException)");
                UnityMainThreadDispatcher.Instance().Enqueue(() => OnDisconnected.Invoke(DisconnectReason.Error));
            }
        }

        /// <summary> Read specific length of stream </summary>
        private bool ReadStream(NetworkStream stream, byte[] buffer, int length)
        {
            int totalRead = 0;

            while (totalRead < length)
            {
                int bytesRead = stream.Read(buffer, totalRead, length - totalRead);

                if (bytesRead == 0)
                    return false;

                totalRead += bytesRead;
            }

            return true;
        }

        /// <summary> Converts a URL to an IP address. Do not include http/https in the url </summary>
        private string GetIPFromURL(string url)
        {
            try
            {
                IPAddress[] addresses = Dns.GetHostAddresses(serverConfig.Url);
                if (addresses.Length > 0)
                {
                    Debug.Log("[ConnectionManager] IP Address: " + addresses[0].ToString());
                    return addresses[0].ToString();
                }
            }
            catch (Exception e)
            {
                Debug.LogError("[ConnectionManager] DNS lookup failed: " + e);
            }
            return "";
        }

        /// <summary> Send message to server using socket connection. </summary> 	
        public static void SendPacket(SocketPacketBase packet)
        {
            if (!Connected) return;

            try
            {
                byte[] payload = packet.Bytes();
                byte[] lengthBuffer = BitConverter.GetBytes(payload.Length);

                var stream = Instance._socketConnection.GetStream();
                stream.Write(lengthBuffer, 0, 4);
                stream.Write(payload, 0, payload.Length);
            }
            catch (SocketException socketException)
            {
                //doesn't get caught for some reason?
                Debug.Log("[ConnectionManager] Error while sending packet: " + socketException + "\n" + packet.Json());
            }
            catch (System.IO.IOException ioe)
            {
                Debug.Log("[ConnectionManager] Error while sending packet: " + ioe + "\n" + packet.Json());
            }
        }

        /// <summary> Called when TCP client successfully connects </summary>
        private void OnConnection(ConnectPacket packet)
        {
            PlayerData.id = packet.id;
            if (OnConnected != null)
            {
                UnityMainThreadDispatcher.Instance().Enqueue(() => OnConnected.Invoke());
            }
        }

        /// <summary> 
        /// Use RegisterCallback&lt;PacketType&gt;(route, function), not RegisterCallback(route, (PacketType) => function)<br/>
        /// Dynamic functions cannot be mapped and can not be removed with RemoveCallback() 
        /// </summary>
        public static void RegisterCallback<PacketType>(string route, UnityAction<PacketType> callback) where PacketType : SocketPacketBase
        {
            if (!routes.ContainsKey(route))
            {
                routes.Add(route, new StringEvent());
            }
            if (!_actionMap.ContainsKey(route))
            {
                UnityAction<string> wrappedCallback = (data) => callback.Invoke(JsonUtility.FromJson<PacketType>(data));
                _actionMap[callback] = wrappedCallback;
            }
            routes[route].AddListener(_actionMap[callback]);
        }

        /// <summary> 
        /// Use RemoveCallback&lt;PacketType&gt;(route, function), not RemoveCallback(route, (PacketType) => function)<br/>
        /// Dynamic functions cannot be mapped and can not be removed with RemoveCallback() 
        /// </summary>
        public static void RemoveCallback<PacketType>(string route, UnityAction<PacketType> callback) where PacketType : SocketPacketBase
        {
            if (!routes.ContainsKey(route))
            {
                Debug.LogWarning("[ConnectionManager] Route not registered");
                return;
            }
            if (!_actionMap.ContainsKey(callback))
            {
                Debug.LogWarning("[ConnectionManager] Callback not registered");
                return;
            }
            routes[route].RemoveListener(_actionMap[callback]);
        }

        private static void InvokeRoute(string route, string data)
        {
#if UNITY_EDITOR
            Debug.Log("[ConnectionManager] Received: " + route + "\n" + data);
#endif

            if (routes.ContainsKey(route))
            {
                UnityMainThreadDispatcher.Instance().Enqueue(() => routes[route].Invoke(data));
            }
        }

        public static IEnumerator Get(string url, System.Action<string> onSuccess, System.Action<string> onFail = null)
        {
            using (WWW www = new WWW(url))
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

        public void Disconnect()
        {
            if (!Connected) return;

            _socketConnection.Client.Shutdown(SocketShutdown.Both);
            _socketConnection.Client.Close();
            _socketConnection.Close();
            Debug.Log("[ConnectionManager] Disconnected");
        }

        void OnApplicationQuit()
        {
            Disconnect();
        }
    }
}
