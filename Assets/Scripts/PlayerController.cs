using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    Rigidbody2D rb;
    InputAction moveAction;
    Vector2 direction;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");
    }

    void Update()
    {
        // Προς τα πού θέλει να πάει ο παίκτης
        direction = moveAction.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        // Η κίνηση με φυσική γίνεται στο FixedUpdate
        rb.linearVelocity = direction * speed;
    }
}
