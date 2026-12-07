using UnityEngine;

public class SandTrap : MonoBehaviour
{
    [Header("Sand Settings")]
    public float speedMultiplier = 0.98f;
    public float minimumSpeed = 0.15f;

    [Header("Sand Particles")]
    public ParticleSystem sandParticles;
    [Tooltip("Speed at which the trail reaches full density.")]
    public float maximumParticleSpeed = 4f;
    [Tooltip("Particles per world unit travelled at full speed.")]
    public float maximumParticlesPerUnit = 10f;
    [Tooltip("Particles per world unit travelled at low speed.")]
    public float minimumParticlesPerUnit = 4f;
    [Tooltip("Below this speed, no particles are emitted.")]
    public float minimumEmitSpeed = 0.1f;

    private Rigidbody2D ballBody;
    private bool skipNextFrame;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        SpiniAudio.Cue(a=>a.sandEntry);
        ballBody = other.GetComponent<Rigidbody2D>();
        if (ballBody != null) ballBody.linearVelocity *= 0.65f;
        if (ballBody == null || sandParticles == null)
            return;

        // Teleport the system to the ball with emission off, so Rate over
        // Distance doesn't spawn a line of particles across the jump.
        var emission = sandParticles.emission;
        emission.rateOverTime = 0f;
        emission.rateOverDistance = 0f;

        sandParticles.transform.position = ballBody.transform.position;
        skipNextFrame = true;

        if (!sandParticles.isPlaying)
            sandParticles.Play();

        
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        Rigidbody2D body = other.GetComponent<Rigidbody2D>();
        if (body == null)
            return;

        body.linearVelocity *= speedMultiplier;

        if (body.linearVelocity.magnitude < minimumSpeed)
            body.linearVelocity = Vector2.zero;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        ballBody = null;

        if (sandParticles != null)
        {
            var emission = sandParticles.emission;
            emission.rateOverDistance = 0f;
            sandParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    // Runs every rendered frame, so the system follows the ball smoothly.
    private void LateUpdate()
    {
        if (ballBody == null || sandParticles == null)
            return;

        sandParticles.transform.position = ballBody.transform.position;

        var emission = sandParticles.emission;

        if (skipNextFrame)
        {
            skipNextFrame = false;
            emission.rateOverDistance = 0f;
            return;
        }

        float speed = ballBody.linearVelocity.magnitude;

        if (speed < minimumEmitSpeed)
        {
            emission.rateOverDistance = 0f;
            return;
        }

        if (!sandParticles.isPlaying)
            sandParticles.Play();

        float t = Mathf.Clamp01(speed / maximumParticleSpeed);
        emission.rateOverDistance = Mathf.Lerp(minimumParticlesPerUnit, maximumParticlesPerUnit, t);
    }
}