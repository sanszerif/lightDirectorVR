using UnityEngine;

public class LightsUpDownButton : MonoBehaviour
{
    public Transform[] lightRows;

    public void MoveLightsUpDown()
    {
        foreach (Transform row in lightRows)
        {
            foreach (Transform child in row)
            {
                StageLight light = child.GetComponent<StageLight>();
                if (light != null)
                {
                    light.StartMoveUpDown();
                }
            }
        }
    }
}
