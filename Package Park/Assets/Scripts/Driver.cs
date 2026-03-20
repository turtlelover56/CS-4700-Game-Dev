using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Driver : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] float currentSpeed = 0.25f;
    [SerializeField] float regularSpeed = 0.25f;
    [SerializeField] float boostSpeed = 0.5f;
    [SerializeField] TMP_Text boostText;
    private Animator _animator;
    private bool wasWalking = false;

    [Header("Audio")]
    [SerializeField] AudioSource walkingSound;
    [SerializeField] AudioClip pickupSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boostText.gameObject.SetActive(false);  // Hide at start
    }

    // Update is called once per frame
    void Update()
    {
        float verticalMove = 0f;
        float horizontalMove = 0f;
        
        if (Keyboard.current.wKey.isPressed)
            verticalMove += 1f;
        if (Keyboard.current.sKey.isPressed)
            verticalMove -= 1f;
        if (Keyboard.current.aKey.isPressed)
            horizontalMove -= 1f;
        if (Keyboard.current.dKey.isPressed)
            horizontalMove += 1f;
        
        if (verticalMove != 0f || horizontalMove != 0f)
        {
            if (!wasWalking)
            {
                walkingSound.Play();
                _animator.SetBool("WalkingFront", true);
            }
            wasWalking = true;
        }
        else
        {
            walkingSound.Stop();
            _animator.SetBool("WalkingFront", false); 
            wasWalking = false;
        }
        
        // Apply movement
        float verticalMoveAmount = verticalMove * currentSpeed * Time.deltaTime;
        float horizontalMoveAmount = horizontalMove * currentSpeed * Time.deltaTime;
        
        transform.Translate(horizontalMoveAmount, verticalMoveAmount, 0);
    }

    void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Booster"))
        {
            currentSpeed = boostSpeed;
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);
            collision.gameObject.GetComponent<ParticleSystem>().Play(); // Auto destroys booster game object
            boostText.gameObject.SetActive(true); 
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("WorldCollision"))
        {
            currentSpeed = regularSpeed;
            boostText.gameObject.SetActive(false);
        }
        // Challenge:
        // ArrayList of the packages and showing the path to the requester.
    }
}
