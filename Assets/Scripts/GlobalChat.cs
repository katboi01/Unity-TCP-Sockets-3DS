using DataClasses;
using PacketTypes;
using SocketConnection;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GlobalChat : Singleton<GlobalChat> {
    [SerializeField] private Text chatText;
    [SerializeField] private ScrollRect chatScrollRect;

    private RectTransform scrollRectTransform;

    private readonly int MAXMESSAGES = 50;

    private List<ChatMessage> _messages = new List<ChatMessage>();
    private bool _chatOpen;

    void Start()
    {
        scrollRectTransform = chatScrollRect.GetComponent<RectTransform>();
        ConnectionManager.RegisterCallback<ChatPacket>(Routes.Chat, ReceiveMessage);
    }

    void Update()
    {
#if UNITY_N3DS && !UNITY_EDITOR
        var openInput = UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.Left);
        var sendInput = UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.Right);
        var scrollInput = UnityEngine.N3DS.GamePad.GetButtonHold(N3dsButton.Up) ? 1 : UnityEngine.N3DS.GamePad.GetButtonHold(N3dsButton.Down) ? -1 : 0;
#else
        var openInput = Input.GetKeyDown(KeyCode.LeftArrow);
        var sendInput = Input.GetKeyDown(KeyCode.RightArrow);
        var scrollInput = Input.GetKey(KeyCode.UpArrow) ? 1 : Input.GetKey(KeyCode.DownArrow) ? -1 : 0;
#endif

        if (openInput)
        {
            var delta = scrollRectTransform.sizeDelta;
            if (_chatOpen)
            {
                delta.y = 16;
                _chatOpen = false;
            }
            else
            {
                delta.y = 240;
                _chatOpen = true;
            }
            scrollRectTransform.sizeDelta = delta;
            chatScrollRect.verticalNormalizedPosition = 0;
        }

        if (!_chatOpen) return;

        if (sendInput)
        {
            StartCoroutine(WriteMessage());
        }

        if (scrollInput != 0)
        {
            float contentHeight = chatScrollRect.content.sizeDelta.y;
            float contentShift = chatScrollRect.scrollSensitivity * scrollInput * Time.deltaTime;
            chatScrollRect.verticalNormalizedPosition = Mathf.Clamp(chatScrollRect.verticalNormalizedPosition + contentShift / contentHeight, 0, 1);
        }
    }

    public void ReceiveMessage(ChatPacket packet)
    {
        var newTotal = _messages.Count + packet.messages.Count;
        if (newTotal > MAXMESSAGES)
        {
            for (int i = 0; i < newTotal - MAXMESSAGES; i++)
            {
                _messages.RemoveAt(0);
            }
        }

        _messages.AddRange(packet.messages);

        chatText.text = string.Join("\n", _messages.Select(m => "[" + m.TimeStamp() + "] " + m.player + ": " + m.message).ToArray());

        if (!_chatOpen)
        {
            Canvas.ForceUpdateCanvases();
            chatScrollRect.verticalNormalizedPosition = 0f;
        }
    }

    public IEnumerator WriteMessage()
    {
#if UNITY_N3DS && !UNITY_EDITOR
        UnityEngine.N3DS.Keyboard.SetMaxTextLength(32);
        UnityEngine.N3DS.Keyboard.SetText("");
        UnityEngine.N3DS.Keyboard.Show();

        //have to wait 1 frame for keyboard result
        yield return 0;

        var result = UnityEngine.N3DS.Keyboard.GetResult();
        switch (result)
        {
            case N3dsKeyboardResult.Okay:
                {
                    var message = UnityEngine.N3DS.Keyboard.GetText();
                    ConnectionManager.SendPacket(new ChatPacket(message));
                }
                break;
            default:
                ReceiveMessage(new ChatPacket("[only you see this] keyboard result: " + result.ToString()));
                break;
        }
#else
        ConnectionManager.SendPacket(new ChatPacket("Sending from PC not implemented"));
#endif
        yield break;
    }
}
