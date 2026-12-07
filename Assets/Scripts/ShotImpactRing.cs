using System.Collections;
using UnityEngine;

public class ShotImpactRing : MonoBehaviour
{
    public float minRadius = 0.15f;
    public float maxRadius = 0.65f;
    public float duration = 0.18f;
    public float lineWidth = 0.035f;
    public int segments = 48;

    public Color ringColour =
        new Color32(255, 245, 220, 255);

    public Material ringMaterial;

    private LineRenderer ring;
    private Coroutine animationRoutine;

    void Awake()
    {
        ring = gameObject.AddComponent<LineRenderer>();

        ring.useWorldSpace = true;
        ring.loop = true;
        ring.positionCount = segments;
        ring.startWidth = lineWidth;
        ring.endWidth = lineWidth;

        if (ringMaterial != null)
            ring.material = ringMaterial;
        else
            ring.material = new Material(
                Shader.Find("Sprites/Default")
            );

        ring.sortingOrder = 10;
        ring.enabled = false;
    }

    public void PlayRing(Vector3 position, float power)
    {
        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        animationRoutine = StartCoroutine(
            AnimateRing(position, Mathf.Clamp01(power))
        );
    }

    IEnumerator AnimateRing(Vector3 position, float power)
    {
        ring.enabled = true;

        float targetRadius = Mathf.Lerp(
            minRadius,
            maxRadius,
            power
        );

        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            float eased = 1f - Mathf.Pow(1f - t, 3f);

            float radius = Mathf.Lerp(
                0.08f,
                targetRadius,
                eased
            );

            Color colour = ringColour;
            colour.a *= (1f - t) * Mathf.Lerp(
                0.35f, 1f, power
            );

            ring.startColor = colour;
            ring.endColor = colour;

            ring.startWidth = lineWidth * (1f - t);
            ring.endWidth = ring.startWidth;

            for (int i = 0; i < segments; i++)
            {
                float angle =
                    i * Mathf.PI * 2f / segments;

                Vector3 offset = new Vector3(
                    Mathf.Cos(angle) * radius,
                    Mathf.Sin(angle) * radius,
                    0f
                );

                ring.SetPosition(i, position + offset);
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        ring.enabled = false;
        animationRoutine = null;
    }
}