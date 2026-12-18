
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class s_GameStates : MonoBehaviour
{
    public float stressLevel = 0.0f;
    s_GameMenus gameMenus;
    public Text stressNum;
    public AudioSource heartbeatSFX;
    public s_CameraShake cameraShake;

    public Image blackFadeScreen;
    public float fadeDuration = 1f;

    public float timeMinutes = 1;
    public float timeHour = 8;
    private bool isPM = false;
    private bool playingHeartbeat = false;

    void Start()
    {
        gameMenus = FindAnyObjectByType<s_GameMenus>();
        s_MonologueManager.Instance.ShowMonologue(
            "Lots to do today. Thankfully I wrote that todo list on my phone. Now I just need to not have a panic attack."
        );
    }

    void Update()
    {
        stressLevel += Time.deltaTime;

        if (stressNum != null)
        {
            stressNum.text = Mathf.Round(stressLevel).ToString();
        }

        if (stressLevel >= 80)
        {
            timeHour += 2;
            stressLevel = 0;
            StartCoroutine(FadeSequence());
        }

        
        if(stressLevel >= 60)
        {
            if (!playingHeartbeat)
            {
                heartbeatSFX.Play();
                playingHeartbeat = true;
            }
        }
        if (stressLevel < 60)
        {
            if (playingHeartbeat)
            {
                heartbeatSFX.Stop();
                playingHeartbeat = false;
            }
        }

        timeMinutes += Time.deltaTime;
        if(timeMinutes >= 60)
        {
            timeHour++;
            timeMinutes = 0.0f;
        }
        if(timeHour >= 13)
        {
            timeHour = timeHour % 12;
            isPM = true;
        }
        if(timeHour >= 8 && isPM)
        {
            EndGameState();
        }
        
    }

    void EndGameState()
    {
        gameMenus?.ShowLose();
    }

    public void AdjustStress(float stressGain)
    {
        stressLevel += stressGain;
        if(stressLevel <= 0)
            stressLevel = 0.0f;
    }

    private IEnumerator FadeSequence()
    {
        // Fade to black
        yield return Fade(0f, 1f, 0.8f);

        // Stay black for 5 seconds
        yield return new WaitForSeconds(fadeDuration);

        // Fade back to transparent
        yield return Fade(1f, 0f, 0.8f);
    }

    private IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        float elapsed = 0f;
        blackFadeScreen.GetComponent<CanvasGroup>().alpha = startAlpha;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            blackFadeScreen.GetComponent<CanvasGroup>().alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                elapsed / duration
            );
            yield return null;
        }
        blackFadeScreen.GetComponent<CanvasGroup>().alpha = endAlpha;
    }
}
