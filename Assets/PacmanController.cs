using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PacmanController : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    private Vector2 direction = Vector2.zero;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic; // pas d'effet de gravité
        rb.freezeRotation = true; // évite les rotations bizarres
    }

    void Update()
    {
        // Détection des touches
        if (Input.GetKey(KeyCode.UpArrow))
            direction = Vector2.up;
        else if (Input.GetKey(KeyCode.DownArrow))
            direction = Vector2.down;
        else if (Input.GetKey(KeyCode.LeftArrow))
            direction = Vector2.left;
        else if (Input.GetKey(KeyCode.RightArrow))
            direction = Vector2.right;
        else
            direction = Vector2.zero;
    }

    void FixedUpdate()
    {
        // Déplacement constant
        if (direction != Vector2.zero)
        {
            rb.MovePosition(rb.position + direction.normalized * speed * Time.fixedDeltaTime);
        }
    }
}
