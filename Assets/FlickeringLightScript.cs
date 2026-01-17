using UnityEngine;

[RequireComponent(typeof(Light))]
public class FlickeringLightScript : MonoBehaviour
{
    private Light lightToFlicker;

    [SerializeField, Range(0f, 6f), Tooltip("Minimum intensity of the flickering light.")]
    private float minIntensity = 1.7f;

    [SerializeField, Range(0f, 6f), Tooltip("Maximum intensity of the flickering light.")]
    private float maxIntensity = 6.8f;

    [SerializeField, Min(0f), Tooltip("Time interval between intensity changes.")]
    private float timeBetweenIntensity = 0.1f;

    private float flickerTimer;

    private void Awake()
    {
        lightToFlicker = GetComponent<Light>();
        ValidateIntensityBounds();
    }

    private void Update()
    {
        flickerTimer += Time.deltaTime;
        if (flickerTimer >= timeBetweenIntensity)
        {
            lightToFlicker.intensity = UnityEngine.Random.Range(minIntensity, maxIntensity);
            flickerTimer = 0f;
        }
    }

    private void ValidateIntensityBounds()
    {
        if (minIntensity > maxIntensity)
        {
            Debug.LogWarning("Min Intensity is greater than Max Intensity. Swapping values!");
            (minIntensity, maxIntensity) = (maxIntensity, minIntensity);
        }
    }
}
