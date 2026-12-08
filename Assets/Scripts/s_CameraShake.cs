
using UnityEngine;
using System.Collections;

public class s_CameraShake : MonoBehaviour
{
    private Vector3 originalPosition;

    public void Shake(float duration, float magnitude)
    {
        StartCoroutine(ShakeCoroutine(duration, magnitude));
    }

    private IEnumerator ShakeCoroutine(float duration, float magnitude)
    {
        originalPosition = transform.localPosition;

        float elapsed = 0f;
        float seed = Random.Range(0f, 100f);

        while (elapsed < duration)
        {
            float x = (Mathf.PerlinNoise(seed, elapsed * 20f) - 0.5f) * 2f;
            float y = (Mathf.PerlinNoise(seed + 1f, elapsed * 20f) - 0.5f) * 2f;

            transform.localPosition = originalPosition +
                new Vector3(x, y, 0f) * magnitude;

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPosition;
    }
}
