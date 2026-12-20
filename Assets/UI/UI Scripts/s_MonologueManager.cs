
using System.Collections;
using TMPro;
using UnityEngine;

public class s_MonologueManager : MonoBehaviour
{
    public static s_MonologueManager Instance;

    [SerializeField] private CanvasGroup panel;
    [SerializeField] private TMP_Text monologueText;

    [Header("Timing")]
    [SerializeField] private float fadeDuration = 0.3f;
    [SerializeField] private float displayDuration = 3f;
    [SerializeField] private float characterDelay = 0.035f;

    private Coroutine currentMonologue;

    private void Awake()
    {
        Instance = this;
        panel.alpha = 0;
        panel.blocksRaycasts = false;   // display-only; don't eat clicks meant for UI underneath (e.g. captcha Verify)
    }

    public void ShowMonologue(string message)
    {
        if (currentMonologue != null)
            StopCoroutine(currentMonologue);

        currentMonologue = StartCoroutine(
            DisplayMonologue(message)
        );
    }

    private IEnumerator DisplayMonologue(string message)
    {
        monologueText.text = message;
        monologueText.maxVisibleCharacters = 0;

        // Fade in
        yield return Fade(0, 1);

        // Typewriter effect
        for (int i = 0; i <= monologueText.textInfo.characterCount; i++)
        {
            monologueText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(characterDelay);
        }

        // Wait after typing finishes
        yield return new WaitForSeconds(displayDuration);

        // Fade out
        yield return Fade(1, 0);

        currentMonologue = null;
    }

    private IEnumerator Fade(float start, float end)
    {
        float elapsed = 0;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            panel.alpha = Mathf.Lerp(
                start, end, elapsed / fadeDuration
            );

            yield return null;
        }

        panel.alpha = end;
    }
}
