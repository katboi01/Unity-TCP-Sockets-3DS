using UnityEngine;

public class Projectile : MonoBehaviour {
    public Rigidbody Rb;
    public DataClasses.Projectile ProjectileData;
    private float lifetime = 3;

    private void Awake()
    {
    }

    private void OnDestroy()
    {
    }

    void OnCollisionEnter(Collision other)
    {
        var player = other.gameObject.GetComponent<PlayerController>();
        if (player != null)
        {
            player.Die();
        }
        Destroy(gameObject);
    }

    public void SetProperties(DataClasses.Projectile projectile)
    {
        this.ProjectileData = projectile;
        transform.position = projectile.Position;
        Rb.velocity = projectile.Velocity;
        gameObject.SetActive(true);
        Destroy(gameObject, lifetime);
    }
}
