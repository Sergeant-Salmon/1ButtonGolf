using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [Header("Wall Collision Shake")]
    public float shakeDuration = 0.12f;
    public float shakeMagnitude = 0.08f;

    [Header("Shot Shake")]
    public float minShotMagnitude = 0.005f;
    public float maxShotMagnitude = 0.08f;

    public float minShotDuration = 0.04f;
    public float maxShotDuration = 0.15f;

    private Vector3 originalPosition;
    private Coroutine shakeRoutine;

    void Awake()
    {
        originalPosition = transform.localPosition;
    }

    public void Shake()
    {
        StartShake(shakeDuration, shakeMagnitude);
    }

    public void ShotShake(float power)
    {
        power = Mathf.Clamp01(power);

        float intensity = power * power;

        float magnitude = Mathf.Lerp(
            minShotMagnitude,
            maxShotMagnitude,
            intensity
        );

        float duration = Mathf.Lerp(
            minShotDuration,
            maxShotDuration,
            power
        );

        StartShake(duration, magnitude);
    }

    private void StartShake(float duration, float magnitude)
    {
        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
        }

        transform.localPosition = originalPosition;

        shakeRoutine = StartCoroutine(
            ShakeRoutine(duration, magnitude)
        );
    }

    IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float progress = elapsed / duration;

            float strength = magnitude * (1f - progress);

            float x = Random.Range(-1f, 1f) * strength;
            float y = Random.Range(-1f, 1f) * strength;

            transform.localPosition = originalPosition
                + new Vector3(x, y, 0f);

            elapsed += Time.deltaTime;

            yield return null;
        }

        transform.localPosition = originalPosition;
        shakeRoutine = null;
    }

    void OnDisable()
    {
        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
            shakeRoutine = null;
        }

        transform.localPosition = originalPosition;
    }
}