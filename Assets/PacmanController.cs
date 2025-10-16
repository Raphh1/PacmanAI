using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PacmanController : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    private Vector2 direction;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Input joueur
        if (Input.GetKey(KeyCode.UpArrow)) direction = Vector2.up;
        if (Input.GetKey(KeyCode.DownArrow)) direction = Vector2.down;
        if (Input.GetKey(KeyCode.LeftArrow)) direction = Vector2.left;
        if (Input.GetKey(KeyCode.RightArrow)) direction = Vector2.right;
    }

    void FixedUpdate()
    {
        // Mouvement physique
        rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);
    }
}
