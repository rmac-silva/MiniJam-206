using UnityEngine;
using UnityEngine.Rendering.Universal;

public class TorchFlicker : MonoBehaviour
{
    private Light2D pointLight;

    [Header("Flicker Settings")]
    [Range(0f,30f)]
    public float baseIntensity = 1.0f;
    [Range(0f,2f)]
    public float flickerAmount = 0.2f;
    [Range(0.01f,1f)]
    public float flickerSpeed = 0.1f;

    [Header("Radius settings")]
    [Range(0f,50f)]
    public float baseRadius = 5.0f;
    [Range(0f,1f)]
    public float radiusVariation = 0.1f;

    private void Awake() {
        pointLight = GetComponent<Light2D>();
    }

    private void Update() {
        
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0.0f);

        //Apply noise to instensity
        pointLight.intensity = baseIntensity + (noise - 0.5f) * flickerAmount;

        //Apply noise to radius
        pointLight.pointLightOuterRadius = baseRadius + (noise - 0.5f) * radiusVariation;
    }
}
