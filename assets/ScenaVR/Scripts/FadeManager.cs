using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadeManager : MonoBehaviour
{
    public static FadeManager Instance { get; private set; }

    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 0.5f; // Configurable en Inspector

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void FadeAndTeleport(Transform playerTransform, Transform targetTransform)
    {
        StartCoroutine(FadeAndTeleportRoutine(playerTransform, targetTransform));
    }

    private IEnumerator FadeAndTeleportRoutine(Transform playerTransform, Transform targetTransform)
    {
        // Fade out (a negro)
        yield return StartCoroutine(Fade(1f));

        // Teletransportar: mover y rotar al jugador al punto de destino
        playerTransform.position = targetTransform.position;
        playerTransform.rotation = targetTransform.rotation;

        // Pequeña pausa para asegurar que el render se actualice (opcional)
        yield return null;

        // Fade in (a transparente)
        yield return StartCoroutine(Fade(0f));
    }

    private IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = fadeImage.color.a;
        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, time / fadeDuration);
            fadeImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        fadeImage.color = new Color(0, 0, 0, targetAlpha);
    }
}