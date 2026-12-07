
using UnityEngine;

public class BallSoundEffects : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip wallHitSound;
    public float minimumImpactSpeed = 0.5f;
    public float volumeMultiplier = 0.3f;

    [Header("Camera Shake")]
    public CameraShake cameraShake;
    public float minimumShakeSpeed = 2f;

    [Header("Impact Cooldown")]
    public float impactCooldown = 0.12f;

    private float lastImpactTime = -1f;

    void OnCollisionEnter2D(Collision2D collision)
    {
        float impactSpeed = collision.relativeVelocity.magnitude;

        if (impactSpeed < minimumImpactSpeed)
            return;

        if (Time.time < lastImpactTime + impactCooldown)
            return;

        lastImpactTime = Time.time;

        // Play impact sound with volume based on collision strength.
        if (!(SpiniAudio.Instance && SpiniAudio.Play(SpiniAudio.Instance.wallBounce,Mathf.Clamp01(impactSpeed*volumeMultiplier))) && audioSource != null && wallHitSound != null)
        {
            float volume = Mathf.Clamp01(
                impactSpeed * volumeMultiplier
            );

            audioSource.PlayOneShot(wallHitSound, volume);
        }

        // Stronger collisions trigger camera shake.
        if (impactSpeed >= minimumShakeSpeed && cameraShake != null)
        {
            cameraShake.Shake();
        }
    }
}
