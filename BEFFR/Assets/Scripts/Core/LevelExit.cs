using UnityEngine;

public class LevelExit : MonoBehaviour
{
    [SerializeField] float exitDelay = 1f;
	new ParticleSystem particleSystem;
    private Animator animator;
    
    void Awake()
    {
        animator = GetComponent<Animator>();
        particleSystem = GetComponent<ParticleSystem>();
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(LoadNextLevel());
        }
    }

    System.Collections.IEnumerator LoadNextLevel()
    {
        animator.SetTrigger("finish");
        particleSystem.Play();
        yield return new WaitForSeconds(exitDelay);
        GameSession.Instance?.LoadNextLevel();
        print("Next Level!");
    }
}