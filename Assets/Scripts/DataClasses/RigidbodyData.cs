using SocketConnection;
using UnityEngine;

namespace DataClasses
{
    [System.Serializable]
    public class RigidbodyData : SocketPacketBase
    {
        public float[] position = new float[] { 0, 0, 0 };
        public float[] rotation = new float[] { 0, 0, 0 };
        public float[] velocity = new float[] { 0, 0, 0 };

        public Vector3 Position
        {
            get { return new Vector3(position[0], position[1], position[2]); }
            set { position[0] = value.x; position[1] = value.y; position[2] = value.z; }
        }
        public Quaternion Rotation
        {
            get { return Quaternion.Euler(rotation[0], rotation[1], rotation[2]); }
            set {
                var euler = value.eulerAngles;
                rotation[0] = euler.x; rotation[1] = euler.y; rotation[2] = euler.z; 
            }
        }
        public Vector3 Velocity
        {
            get { return new Vector3(velocity[0], velocity[1], velocity[2]); }
            set { velocity[0] = value.x; velocity[1] = value.y; velocity[2] = value.z; }
        }

        public RigidbodyData() { }

        public RigidbodyData(Rigidbody rb)
        {
            this.Position = rb.position;
            this.Rotation = rb.rotation;
            this.Velocity = rb.velocity;
        }
    }
}
