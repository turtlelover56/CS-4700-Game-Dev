using System;
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    // ─── Settings ────────────────────────────────────────────────────────
    [Header("Patrol")]
    [SerializeField] float moveSpeed = 3f;

    [Header("Ground/Wall Detection")]
    [SerializeField] Transform groundDetect;
    [SerializeField] Transform wallDetect;
    [SerializeField] float detectRadius = 0.2f;
    [SerializeField] LayerMask groundLayer;

    // ─── State ───────────────────────────────────────────────────────────
    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    Animator animator;

    bool movingRight = true;
    bool isAlive = true;

    // ─── Lifecycle ───────────────────────────────────────────────────────
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        if (!isAlive) return;
        CheckEdges();
        Patrol();
    }

    // ─── Patrol Logic ────────────────────────────────────────────────────
    void Patrol()
    {
        float direction = movingRight ? 1f : -1f;
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
        if (movingRight)
        {
            if (transform.rotation.y != 0)
                Flip(); 
        }
        else
        {
            if (transform.rotation.y != 1)
                Flip();
        }
    }

    void Flip()
    {
        transform.Rotate(Vector3.up, 180); 
    }

    void CheckEdges()
    {
        // Turn around at ledge (no ground detected below)
        bool groundAhead = Physics2D.OverlapCircle(groundDetect.position, detectRadius, groundLayer);
        if (!groundAhead)
            TurnAround();
        else
        {
            bool wallAhead = Physics2D.OverlapCircle(wallDetect.position, detectRadius, groundLayer);
            if (wallAhead)
                TurnAround();
        }
    }

    void TurnAround()
    {
        movingRight = !movingRight;
    }

    // ─── Death ───────────────────────────────────────────────────────────
    public void Die()
    {
        isAlive = false;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;
        GetComponent<Collider2D>().enabled = false;
        animator.SetTrigger("die");
        Destroy(gameObject, 0.8f);
    }
}