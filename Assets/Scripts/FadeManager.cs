using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class FadeManager : MonoBehaviour
{
    [Header("Text Fade Settings")]
    public Text[] textsToFade;
    public float fadeDuration = 1f;
    public float visibleDuration = 2f;

    [Header("Post-Fade Settings")]
    public float waitBeforeNextScene = 2f;
    public string nextSceneName = "Scene_01"; // Leave empty if no scene change

    private void Start()
    {
        // Ensure all texts are transparent at start
        foreach (Text txt in textsToFade)
        {
            txt.color = new Color(txt.color.r, txt.color.g, txt.color.b, 0f);
        }

        StartCoroutine(FadeTextSequence());
    }

    IEnumerator FadeTextSequence()
    {
        foreach (Text txt in textsToFade)
        {
            // Fade In
            float time = 0f;
            while (time < fadeDuration)
            {
                time += Time.deltaTime;
                float alpha = Mathf.Clamp01(time / fadeDuration);
                txt.color = new Color(txt.color.r, txt.color.g, txt.color.b, alpha);
                yield return null;
            }

            // Stay visible
            yield return new WaitForSeconds(visibleDuration);

            // Fade Out
            time = 0f;
            while (time < fadeDuration)
            {
                time += Time.deltaTime;
                float alpha = Mathf.Clamp01(1f - (time / fadeDuration));
                txt.color = new Color(txt.color.r, txt.color.g, txt.color.b, alpha);
                yield return null;
            }
        }

        // Optional: Wait and load next scene
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            yield return new WaitForSeconds(waitBeforeNextScene);
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
