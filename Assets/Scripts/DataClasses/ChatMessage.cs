using System;
using UnityEngine;

namespace DataClasses
{
    [System.Serializable]
    public class ChatMessage
    {
        public string player;
        public string message;
        public long timestamp;

        private string _calculatedTime = null;

        public ChatMessage(string message)
        {
            //server will add user name and time
            this.message = message;
        }

        public string TimeStamp()
        {
            if (_calculatedTime != null) return _calculatedTime;

            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddMilliseconds(timestamp).ToLocalTime();
            _calculatedTime = dateTime.ToString("HH:mm:ss");
            return _calculatedTime;
        }
    }
}
