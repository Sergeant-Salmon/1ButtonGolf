using System.Collections;
using UnityEngine;

public class BallEffects : MonoBehaviour
{
    public Rigidbody2D ballBody;

    [Header("Launch Effect")]
    public float punchScale = 1.4f;
    public float punchDuration = 0.14f;
    public ParticleSystem shotBurst;

    [Header("Movement Effect")]
    public float stretchAmount = 0.15f;
    public float stretchSpeed = 10f;
    public float maxStretchSpeed = 8f;

    [Header("Dynamic Particles")]
    public int minParticles = 4;
    public int maxParticles = 24;
    public float minParticleSpeed = 0.5f;
    public float maxParticleSpeed = 3f;

    [Header("Dynamic Trail")]
    public TrailRenderer ballTrail;
    public float minTrailWidth = 0.04f;
    public float maxTrailWidth = 0.15f;
    public float minTrailTime = 0.08f;
    public float maxTrailTime = 0.3f;

    [Header("Shot Audio")]
    public AudioSource shotAudio;
    public float minVolume = 0.25f;
    public float maxVolume = 0.9f;
    public float minPitch = 0.85f;
    public float maxPitch = 1.15f;

    [Header("Grass Particles")]
    public ParticleSystem grassParticle;
    public float grassParticleMinSpeed = 2.5f;

    private Vector3 originalScale;
    private Coroutine currentPunch;

    void Awake()
    {
        originalScale = transform.localScale;

        if (ballTrail == null)
        {
            ballTrail = GetComponentInChildren<TrailRenderer>();
        }
    }

    void Update()
    {
        if (ballBody == null)
            return;

        float speed = ballBody.linearVelocity.magnitude;

        Vector3 targetScale = originalScale;

        if (speed > 0.1f)
        {
            Vector2 direction =
                ballBody.linearVelocity.normalized;

            float stretch = Mathf.Clamp01(
                speed / maxStretchSpeed
            ) * stretchAmount;

            targetScale.x =
                originalScale.x * (1f + stretch);

            targetScale.y =
                originalScale.y * (1f - stretch);

            float angle = Mathf.Atan2(
                direction.y,
                direction.x
            ) * Mathf.Rad2Deg;

            transform.rotation =
                Quaternion.Euler(0f, 0f, angle);
        }
        else
        {
            transform.rotation = Quaternion.identity;
        }

        if (grassParticle != null)
        {
            if (speed > grassParticleMinSpeed)
            {
                if (!grassParticle.isPlaying)
                    grassParticle.Play();
            }
            else
            {
                if (grassParticle.isPlaying)
                    grassParticle.Stop();
            }
        }

        if (currentPunch == null)
        {
            transform.localScale = Vector3.Lerp(
                transform.localScale,
                targetScale,
                Time.deltaTime * stretchSpeed
            );
        }
    }

    public void PlayShotEffect()
    {
        PlayShotEffect(0.5f);
    }

    public void PlayShotEffect(float power)
    {
        power = Mathf.Clamp01(power);

        PlayDynamicParticles(power);
        UpdateTrail(power);
        PlayDynamicSound(power);

        if (currentPunch != null)
        {
            StopCoroutine(currentPunch);
        }

        currentPunch = StartCoroutine(
            PunchScale(power)
        );
    }

    void PlayDynamicParticles(float power)
    {
        if (shotBurst == null || ballBody == null)
            return;

        shotBurst.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        Vector2 shotDirection = ballBody.linearVelocity.normalized;

        if (shotDirection.sqrMagnitude < 0.001f)
            shotDirection = transform.right;

        Vector2 burstDirection = -shotDirection;

        int particleCount = Mathf.RoundToInt(
            Mathf.Lerp(minParticles, maxParticles, power)
        );

        float burstSpeed = Mathf.Lerp(
            minParticleSpeed,
            maxParticleSpeed,
            power
        );

        for (int i = 0; i < particleCount; i++)
        {
            float spread = Random.Range(-35f, 35f);

            Vector3 direction =
                Quaternion.Euler(0f, 0f, spread)
                * (Vector3)burstDirection;

            ParticleSystem.EmitParams particle =
                new ParticleSystem.EmitParams();

            particle.position = shotBurst.transform.position;

            particle.velocity = direction *
                burstSpeed * Random.Range(0.5f, 1.2f);

            shotBurst.Emit(particle, 1);
        }
    }

    void UpdateTrail(float power)
    {
        if (ballTrail == null)
            return;

        ballTrail.startWidth = Mathf.Lerp(
            minTrailWidth,
            maxTrailWidth,
            power
        );

        ballTrail.endWidth = 0f;

        ballTrail.time = Mathf.Lerp(
            minTrailTime,
            maxTrailTime,
            power
        );
    }

    void PlayDynamicSound(float power)
    {
        if (SpiniAudio.Instance && SpiniAudio.Play(SpiniAudio.Instance.shot, Mathf.Lerp(minVolume,maxVolume,power),Mathf.Lerp(maxPitch,minPitch,power))) return;
        if (shotAudio == null || shotAudio.clip == null)
            return;

        shotAudio.volume = Mathf.Lerp(
            minVolume,
            maxVolume,
            power
        );

        shotAudio.pitch = Mathf.Lerp(
            maxPitch,
            minPitch,
            power
        );

        shotAudio.Play();
    }

    IEnumerator PunchScale(float power)
    {
        float elapsed = 0f;

        float strength = Mathf.Lerp(
            1.05f,
            punchScale,
            power
        );

        float duration = Mathf.Lerp(
            punchDuration * 0.5f,
            punchDuration,
            power
        );

        Vector3 enlargedScale = new Vector3(
            originalScale.x * strength,
            originalScale.y / strength,
            originalScale.z
        );

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / duration
            );

            float eased = 1f - Mathf.Pow(1f - t, 3f);

            transform.localScale = Vector3.Lerp(
                enlargedScale,
                originalScale,
                eased
            );

            yield return null;
        }

        transform.localScale = originalScale;
        currentPunch = null;
    }

    void OnDisable()
    {
        if (currentPunch != null)
        {
            StopCoroutine(currentPunch);
            currentPunch = null;
        }
    }
}