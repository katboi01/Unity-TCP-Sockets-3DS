using UnityEngine;

public class PlayerController : CharacterBase
{
    public float ShootSpeed;

    [SerializeField]
    Transform _projectileSource;

    protected float _turnSmoothness = 0.1f;
    private int _projectileId = 0;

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
            _projectileId = (_projectileId + 1) % 100;
            var pos = _projectileSource.position;
            var vel = _projectileSource.forward * ShootSpeed;
            ConnectionManager.Instance.NewProjectiles.Add(new DataClasses.Projectile() { 
                position = new float[] { pos.x, pos.y, pos.z },
                velocity = new float[] { vel.x, vel.y, vel.z },
                owner = ConnectionManager.Instance.PlayerData.id,
                id = _projectileId,
            });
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