using UnityEngine;

public class ToggleLights : MonoBehaviour
{
    private Light[] allLights;

    private void Start()
    {
        allLights = FindObjectsOfType<Light>(); 
    }

    public void ToggleAllLights()
    {
        bool lightsEnabled = !allLights[0].enabled;
        foreach (Light light in allLights)
        {
            light.enabled = lightsEnabled; 
        }
    }
}