using System;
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

    void Update()
    {
        if(lifetime > 0)
        {
            lifetime -= Time.deltaTime;
            if(lifetime <= 0)
            {
                if (ProjectileData.owner == ConnectionManager.Instance.PlayerData.id)
                {
                    ConnectionManager.Instance.DestroyedProjectiles.Add(new DataClasses.Projectile()
                    {
                        owner = ConnectionManager.Instance.PlayerData.id,
                        id = ProjectileData.id,
                    });
                }
            }
        }
    }

    void OnCollisionEnter()
    {
        var colliders = Physics.OverlapSphere(transform.position, 6);
        foreach (var collider in colliders)
        {
            var chara = collider.GetComponent<CharacterBase>();
            if (chara != null)
            {
                chara.Rb.AddExplosionForce(100, transform.position, 6);
            }
        }
        gameObject.SetActive(false);

        if(ProjectileData.owner == ConnectionManager.Instance.PlayerData.id)
        {
            ConnectionManager.Instance.DestroyedProjectiles.Add(new DataClasses.Projectile()
            {
                owner = ConnectionManager.Instance.PlayerData.id,
                id = ProjectileData.id,
            });
        }
    }

    public void SetProperties(DataClasses.Projectile projectile)
    {
        this.ProjectileData = projectile;
        transform.position = new Vector3(projectile.position[0], projectile.position[1], projectile.position[2]);
        Rb.velocity = new Vector3(projectile.velocity[0], projectile.velocity[1], projectile.velocity[2]);
        gameObject.SetActive(true);
    }
}
