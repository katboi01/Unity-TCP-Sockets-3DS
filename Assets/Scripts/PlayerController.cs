using PacketTypes;
using SocketConnection;
using UnityEngine;

public class PlayerController : CharacterBase
{
    [SerializeField] Transform _projectileSource;
    [SerializeField] float _shootSpeed;

    private float _respawnTimer;

    protected override void Start()
    {
        base.Start();
    }

    protected void Update()
    {
        if(_respawnTimer > 0)
        {
            _respawnTimer -= Time.deltaTime;
            if(_respawnTimer <= 0)
            {
                Respawn();
            }
            return;
        }

#if UNITY_N3DS && !UNITY_EDITOR
        if(UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.X) || UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.Y) || UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.A) || UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.B))
        {
#else
        if (Input.GetKeyDown(KeyCode.Space))
        {
#endif
            var pos = _projectileSource.position;
            var vel = _projectileSource.forward * _shootSpeed;
            var projectile = new DataClasses.Projectile(ConnectionManager.PlayerData.id, pos, vel);
            ConnectionManager.SendPacket(new GameProjectileSpawnPacket(projectile));
        }
    }

    protected void FixedUpdate()
    {
        if (_isAlive)
        {
#if UNITY_N3DS && !UNITY_EDITOR
            var act = UnityEngine.N3DS.GamePad.CirclePad;
#else
            var act = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
#endif
            Move(act);
        }

        if (ConnectionManager.Connected)
        {
            var playerData = new GameUpdatePacket(Rb, _isAlive);

            ConnectionManager.SendPacket(playerData);
        }
    }

    public override void Die()
    {
        base.Die();
        _respawnTimer = 3;
    }

    public override void Respawn()
    {
        base.Respawn();
        Rb.position = GameplayController.GetRespawnCoordinates();
    }
}