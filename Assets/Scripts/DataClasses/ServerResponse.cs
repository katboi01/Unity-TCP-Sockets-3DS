using System;

namespace DataClasses
{
    [System.Serializable]
    public class ServerData
    {
        public Int64 time;

        public DateTime Time { get { return UnixTimeStampToDateTime(time); } }

        private DateTime UnixTimeStampToDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddMilliseconds(unixTimeStamp).ToLocalTime();
            return dateTime;
        }
    }

    [System.Serializable]
    public class ServerResponse<T>
    {
        public ServerData server;
        public T data;
    }
}