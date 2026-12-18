using UnityEngine;

public class TorchFlicker : MonoBehaviour
{
    [SerializeField] private Light torchLight;

    [SerializeField] private float minIntensity = 1.5f;
    [SerializeField] private float maxIntensity = 3.5f;
    [SerializeField] private float flickerSpeed = 8f;

    private float noiseOffset;
    void Start() {
        if (torchLight == null) {
            torchLight = GetComponent<Light>();
            if (torchLight == null) {
                torchLight = GetComponentInChildren<Light>();
            
            }
        }
            
        noiseOffset = Random.Range(0f, 1000f);
        
    }

    void Update() {
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed + noiseOffset, 0f);
        torchLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, noise);
    }
}
