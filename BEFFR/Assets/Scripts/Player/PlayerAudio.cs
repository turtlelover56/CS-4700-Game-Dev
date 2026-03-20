using UnityEngine;
using FMODUnity;

public class PlayerAudio : MonoBehaviour
{
    [SerializeField] private EventReference shootSfxRef;
    [SerializeField] private EventReference jumpSfxRef;
    [SerializeField] private EventReference damageSfxRef;

    public void PlayShoot()
    {
        // Plays at the object's world position (3D spatialized automatically)
        RuntimeManager.PlayOneShot(shootSfxRef, transform.position);
    }

    public void PlayJump()
    {
        RuntimeManager.PlayOneShot(jumpSfxRef, transform.position);
    }

    public void PlayDamage()
    {
        RuntimeManager.PlayOneShot(damageSfxRef, transform.position);
    }
}