using PacketTypes;
using SocketConnection;
using UnityEngine;

public class PlayerController : CharacterBase
{
    public float ShootSpeed;

    [SerializeField]
    Transform _projectileSource;

    protected float _turnSmoothness = 0.1f;

    protected override void Start()
    {
        base.Start();
    }

    protected void Update()
    {
#if UNITY_N3DS && !UNITY_EDITOR
        if(UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.X) || UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.Y) || UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.A) || UnityEngine.N3DS.GamePad.GetButtonTrigger(N3dsButton.B))
        {
#else
        if (Input.GetKeyDown(KeyCode.Space))
        {
#endif
            var pos = _projectileSource.position;
            var vel = _projectileSource.forward * ShootSpeed;
            var projectile = new DataClasses.Projectile(ConnectionManager.PlayerData.id, pos, vel);
            ConnectionManager.SendPacket(new GameProjectileSpawnPacket(projectile));
        }
    }

    protected void FixedUpdate()
    {
#if UNITY_N3DS && !UNITY_EDITOR
        var act = UnityEngine.N3DS.GamePad.CirclePad;
#else
        var act = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
#endif

        Move(act);
    }
}