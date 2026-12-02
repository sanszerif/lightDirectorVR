using UnityEngine;
using System.Collections;

public class WaveButton : MonoBehaviour
{
    public Transform[] lightRows; 
    public float waveSpeed = 0.5f; 
    public float waveAmplitude = 0.3f;

    public void StartWave()
    {
        StartCoroutine(WaveCoroutine());
    }

    IEnumerator WaveCoroutine()
    {
        while (true)
        {
            float time = Time.time;

            foreach (Transform row in lightRows)
            {
                foreach (Transform child in row)
                {
                    StageLight light = child.GetComponent<StageLight>();
                    if (light != null)
                    {
                        Vector3 newPos = light.originalPosition;
                        newPos.y += Mathf.Sin(time * waveSpeed + child.position.x) * waveAmplitude;
                        child.position = newPos;
                    }
                }
            }

            yield return null;
        }
    }
}