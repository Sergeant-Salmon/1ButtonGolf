
using System.Collections;
using UnityEngine;

public class HoleController : MonoBehaviour
{
    public PowerController powerController;
    public ParticleSystem holeParticles;

    [Header("Hole Settings")]
    public float maxEntrySpeed = 2f;
    public float sinkDuration = 0.3f;

    [Header("Sink Effect")]
    public float sinkSquash = 0.8f;

    private bool completed = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (completed || !other.CompareTag("Player"))
            return;

        Rigidbody2D ballBody = other.GetComponent<Rigidbody2D>();

        if (ballBody == null)
            return;

        // The ball must be moving slowly enough to sink.
        if (ballBody.linearVelocity.magnitude > maxEntrySpeed)
            return;

        completed = true;
        SpiniAudio.Cue(a=>a.holeSink);
        StartCoroutine(SinkBall(other.transform, ballBody));
    }

    IEnumerator SinkBall(Transform ballTransform, Rigidbody2D ballBody)
    {
        BallEffects ballEffects = ballTransform.GetComponent<BallEffects>();

        if (ballEffects != null)
            ballEffects.enabled = false;

        ballBody.linearVelocity = Vector2.zero;
        ballBody.angularVelocity = 0f;
        ballBody.simulated = false;

        Vector3 originalScale = ballTransform.localScale;

        float elapsed = 0f;

        while (elapsed < sinkDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / sinkDuration);

            // Accelerates the sinking animation.
            float easedProgress = progress * progress;

            Vector3 targetScale = new Vector3(
                originalScale.x * sinkSquash,
                originalScale.y * sinkSquash,
                originalScale.z
            );

            ballTransform.localScale = Vector3.Lerp(
                originalScale,
                targetScale,
                easedProgress
            );

            ballTransform.localScale = Vector3.Lerp(
                ballTransform.localScale,
                Vector3.zero,
                easedProgress
            );

            yield return null;
        }

        ballTransform.localScale = Vector3.zero;

        // Play the hole completion particles.
        if (holeParticles != null)
        {
            holeParticles.transform.position = transform.position;
            holeParticles.gameObject.SetActive(true);
            holeParticles.Play();
        }

        yield return new WaitForSeconds(0.15f);

        if (powerController != null)
            powerController.CompleteHole();
    }

    public void ResetHole()
    {
        completed = false;
    }
}
