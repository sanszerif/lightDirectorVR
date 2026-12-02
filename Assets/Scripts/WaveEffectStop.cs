using UnityEngine;

public class StopButton : MonoBehaviour
{
    public WaveButton waveButton;

    public void StopWave()
    {
        if (waveButton != null)
        {
            waveButton.StopAllCoroutines(); 
            ResetLightPositions(); 
        }
    }

    void ResetLightPositions()
    {
        foreach (Transform row in waveButton.lightRows)
        {
            foreach (Transform child in row)
            {
                StageLight light = child.GetComponent<StageLight>();
                if (light != null)
                {
                    child.position = light.originalPosition;
                }
            }
        }
    }
}

