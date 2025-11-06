using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    private Vector3 originPos;
    private Coroutine shakeRoutine;

    public void Shake(float duration = 0.5f, float magnitude = 10.5f)
    {
        if(shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
            transform.position = originPos;
        }

        shakeRoutine = StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        originPos = transform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f,1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.position = originPos + new Vector3(x, y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = originPos;
        shakeRoutine = null;
    }
}
