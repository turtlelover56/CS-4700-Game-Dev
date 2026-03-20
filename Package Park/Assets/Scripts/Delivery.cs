using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Delivery : MonoBehaviour
{
    [SerializeField] int currentPackage = -1;
    [Header("UI")]
    [SerializeField] TMP_Text winText;
    [SerializeField] TMP_Text deathText;
    [SerializeField] TMP_Text boostText;
    [SerializeField] Button restartButton;
    private int score = 0;

    [Header("Audio")]
    [SerializeField] AudioSource baseMusic;
    [SerializeField] AudioClip deliverySound;
    [SerializeField] AudioClip winSound;
    [SerializeField] AudioClip deathSound;    

    void Start()
    {
        winText.gameObject.SetActive(false);  // Hide at start
        deathText.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false); 
        //targets = GameObject.FindGameObjectsWithTag("Target");
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Package") && currentPackage == -1) 
        {
            currentPackage = collision.gameObject.GetComponent<Package>().PackageIndex;
            Debug.Log("Picked up package! Index: " + currentPackage);
            collision.gameObject.GetComponent<ParticleSystem>().Play(); // Auto destroys package game object      
        } else if (collision.CompareTag("Target") && currentPackage != -1)
        {
            if (collision.gameObject.GetComponent<Target>().Deliver(currentPackage))
            {
                
                score += 1;
                currentPackage = -1;
                Destroy(collision.gameObject.transform.parent.gameObject);
                if (score == 4)
                {
                    baseMusic.Stop();
                    AudioSource.PlayClipAtPoint(winSound, transform.position);
                    boostText.gameObject.SetActive(false);
                    winText.gameObject.SetActive(true);  
                    restartButton.gameObject.SetActive(true);    
                    Destroy(gameObject);
                                 
                } else
                {
                    AudioSource.PlayClipAtPoint(deliverySound, transform.position);
                }
            } else
            {
                baseMusic.Stop();
                AudioSource.PlayClipAtPoint(deathSound, transform.position);
                boostText.gameObject.SetActive(false);
                deathText.gameObject.SetActive(true);
                restartButton.gameObject.SetActive(true);  
                Destroy(gameObject);
            }
        }
    }
}
