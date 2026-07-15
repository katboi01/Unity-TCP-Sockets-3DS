using UnityEngine;

namespace DataClasses
{
    [System.Serializable]
    public class Projectile : RigidbodyData
    {
        public string owner;

        public Projectile(string owner, Vector3 position, Vector3 velocity)
        {
            this.owner = owner;
            this.position = new float[] { position.x, position.y, position.z };
            this.velocity = new float[] { velocity.x, velocity.y, velocity.z };
        }
    }
}
