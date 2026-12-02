using UnityEngine;
using System.Collections;

public class ColourRandom : MonoBehaviour
{
    private Light[] allLights;
    private Color[] presetColors = { Color.white, Color.blue, Color.red, Color.green };
    private int currentColorIndex = 0;
    private bool isRandomMode = false;

    private void Start()
    {
        allLights = FindObjectsOfType<Light>();
    }

    public void CycleColors()
    {
        if (!isRandomMode)
        {
            foreach (Light light in allLights)
            {
                light.color = presetColors[currentColorIndex];
            }

            currentColorIndex = (currentColorIndex + 1) % presetColors.Length;

            if (currentColorIndex == 0)
            {
                isRandomMode = true;
                StartCoroutine(RandomColorCoroutine()); 
        }
        }
        else
        {
            StopCoroutine(RandomColorCoroutine()); // Stop the coroutine
            isRandomMode = false;
            currentColorIndex = 0;
            foreach (Light light in allLights)
            {
                light.color = presetColors[currentColorIndex]; // Set to white
            }
        }
    }

    IEnumerator RandomColorCoroutine()
    {
        while (isRandomMode)
        {
            foreach (Light light in allLights)
            {
                light.color = Random.ColorHSV();
            }
            yield return new WaitForSeconds(3f); // Wait for 3 seconds
        }
    }
}
