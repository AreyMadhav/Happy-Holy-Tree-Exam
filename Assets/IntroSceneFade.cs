using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class IntroSceneFade : MonoBehaviour
{
    public Text introText;   // Text you want to fade in/out
    public float fadeDuration = 1f;
    public float waitTimeBeforeFadeOut = 10f; // Time to wait before fade-out

    private void Start()
    {
        // Start fading in and out the text
        StartCoroutine(FadeInAndFadeOutText());
    }

    IEnumerator FadeInAndFadeOutText()
    {
        // Fade in text (from transparent to opaque)
        float time = 0f;
        Color originalColor = introText.color;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float alpha = time / fadeDuration;  // Fade to opaque
            introText.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }

        // Wait for specified time before fade-out
        yield return new WaitForSeconds(waitTimeBeforeFadeOut);

        // Fade out text (from opaque to transparent)
        time = 0f;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float alpha = 1f - (time / fadeDuration);  // Fade to transparent
            introText.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }

        // Optionally, load another scene after the fade-out, for example:
        // SceneManager.LoadScene("NextScene");
    }
}
