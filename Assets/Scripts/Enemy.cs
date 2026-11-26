using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = 6f;
    [SerializeField] private float activationDistance = 30f;
    [SerializeField] private float groundCheckDistance = 1.5f;
    [SerializeField] private LayerMask floorLayer;

    Rigidbody2D rb;
    Transform player;
    bool isActive;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null) player = playerObject.transform;
    }

    void FixedUpdate()
    {
        // Wait until the player is near, so the enemy doesn't walk away before we see it
        if (!isActive)
        {
            if (player == null) return;
            if (Vector2.Distance(player.position, rb.position) > activationDistance) return;
            isActive = true;
        }

        MoveAlongFloor();
    }

    private void MoveAlongFloor()
    {
        RaycastHit2D hit = Physics2D.Raycast(rb.position, Vector2.down, groundCheckDistance, floorLayer);

        if (hit)
        {
            Vector2 tangent = new Vector2(-hit.normal.y, hit.normal.x);
            rb.linearVelocity = tangent * speed;

            float targetAngle = Mathf.Atan2(hit.normal.y, hit.normal.x) * Mathf.Rad2Deg - 90f;
            rb.rotation = Mathf.LerpAngle(rb.rotation, targetAngle, 10f * Time.fixedDeltaTime);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.rigidbody != null && collision.rigidbody.CompareTag("Player"))
        {
            CrashDetector crashDetector = collision.rigidbody.GetComponentInChildren<CrashDetector>();
            if (crashDetector != null)
            {
                crashDetector.Crash();
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance);
    }
}

