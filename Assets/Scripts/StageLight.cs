using UnityEngine;
using System.Collections;

public class StageLight : MonoBehaviour
{  
    public Vector3 originalPosition;
    public Transform[] lightTransforms; 
    public float moveDuration = 1f; 
    public float maxAngle = 90f;   

    public Quaternion targetRotation; 

    void Start()
    {
        originalPosition = transform.position; 

        targetRotation = Quaternion.Euler(maxAngle, 0, 0); 
    }
    
    public void StartMoveUpDown()
    {
        StopAllCoroutines();
        StartCoroutine(MoveUpDownCoroutine());
    }

    IEnumerator MoveUpDownCoroutine()
    {
        for (int i = 0; i < 2; i++) 
        {
            float timer = 0f;
            Quaternion startRotation;
           for (int j = 0; j < lightTransforms.Length; j++)
            {
                startRotation = lightTransforms[j].localRotation;

                while (timer < moveDuration)
                {
                    timer += Time.deltaTime;
                    float t = timer / moveDuration;
                    t = 1f - Mathf.Pow(1f - t, 3f); 

                    lightTransforms[j].localRotation = Quaternion.Lerp(startRotation, targetRotation, t);
                    yield return null; 
                }
            timer = 0f;
            }   
        }
    }
}
