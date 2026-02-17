using UnityEngine;

namespace DataClasses
{
    [System.Serializable]
    public class Player
    {
        public string id; //UUID - todo: something shorter
        public string name;
        public float[] position = new float[] { 0, 0, 0 };
        public float[] rotation = new float[] { 0, 0, 0 };
        public float[] velocity = new float[] { 0, 0, 0 };

        public Vector3 Position
        {
            get { return new Vector3(position[0], position[1], position[2]); }
        }
        public Quaternion Rotation
        {
            get { return Quaternion.Euler(rotation[0], rotation[1], rotation[2]); }
        }
        public Vector3 Velocity
        {
            get { return new Vector3(velocity[0], velocity[1], velocity[2]); }
        }
    }
}
