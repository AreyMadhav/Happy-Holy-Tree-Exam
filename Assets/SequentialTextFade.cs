using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SequentialTextFade : MonoBehaviour
{
    public Text[] texts;
    public float fadeDuration = 1f;
    public float visibleDuration = 2f;

    private void Start()
    {
        // Ensure all texts are invisible at start
        foreach (Text txt in texts)
        {
            txt.color = new Color(txt.color.r, txt.color.g, txt.color.b, 0);
        }

        StartCoroutine(PlayFadeSequence());
    }

    IEnumerator PlayFadeSequence()
    {
        foreach (Text txt in texts)
        {
            // Fade in
            float time = 0f;
            while (time < fadeDuration)
            {
                time += Time.deltaTime;
                float alpha = Mathf.Clamp01(time / fadeDuration);
                txt.color = new Color(txt.color.r, txt.color.g, txt.color.b, alpha);
                yield return null;
            }

            // Wait while fully visible
            yield return new WaitForSeconds(visibleDuration);

            // Fade out
            time = 0f;
            while (time < fadeDuration)
            {
                time += Time.deltaTime;
                float alpha = Mathf.Clamp01(1f - (time / fadeDuration));
                txt.color = new Color(txt.color.r, txt.color.g, txt.color.b, alpha);
                yield return null;
            }
        }

        // All texts done: optionally load next scene or fade the screen
    }
}
