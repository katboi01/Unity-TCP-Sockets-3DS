using DataClasses;
using UnityEngine;
using UnityEngine.UI;

public class CharacterBase : MonoBehaviour
{
    [SerializeField] protected float moveSpeed = 15;
    [SerializeField] protected float rotateSpeed = 5;
    [SerializeField] protected Text nameLabel;

    public Player ControllingPlayer;

    public Rigidbody Rb;

    protected virtual void Awake()
    {
        Rb = GetComponent<Rigidbody>();
    }

    protected virtual void Start()
    {
    }

    public void SetPlayer(Player player)
    {
        ControllingPlayer = player;
        nameLabel.text = player.name;
    }

    public void Move(Vector2 moveInput)
    {
        Rb.AddForce(moveInput.y * moveSpeed * transform.forward - Rb.velocity);
        Rb.angularVelocity = moveInput.x * rotateSpeed * Vector3.up;
    }

    public void SetRigidbodyProperties(Vector3 position, Quaternion rotation, Vector3 velocity)
    {
        Rb.angularVelocity = Vector3.zero;
        Rb.position = position;
        Rb.rotation = rotation;
        Rb.velocity = velocity;
    }
}
