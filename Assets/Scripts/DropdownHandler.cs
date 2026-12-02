using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DropdownHandler : MonoBehaviour
{
    public TMP_Dropdown dropdown;
    public GameObject GroundStageLightPrefab;
    public GameObject TrussStageLightPrefab;
    public GameObject BeamLightPrefab;

    void Start()
    {
        dropdown.onValueChanged.AddListener(OnDropdownValueChanged);
    }

    void OnDropdownValueChanged(int index)
    {
        switch (index)
        {
            case 0:
                Instantiate(GroundStageLightPrefab, transform.position, Quaternion.identity);
                break;
            case 1:
                Instantiate(TrussStageLightPrefab, transform.position, Quaternion.identity);
                break;
            case 2:
                Instantiate(BeamLightPrefab, transform.position, Quaternion.identity);
                break;
            default:
                break;
        }
    }
}
