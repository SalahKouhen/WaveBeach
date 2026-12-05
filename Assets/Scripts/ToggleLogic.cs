using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToggleLogic : MonoBehaviour
{

    public GameObject CPUplane;
    public GameObject GPUplane;

    public Toggle CPUtoggle;
    public Toggle GPUtoggle;

    // Start is called before the first frame update
    void Start()
    {
        CPUtoggle.onValueChanged.AddListener(delegate { CPUclicked(); });
        GPUtoggle.onValueChanged.AddListener(delegate { GPUclicked(); });
    }

    void CPUclicked()
    {
        if (CPUtoggle.isOn) {
            GPUplane.SetActive(false);
            CPUplane.SetActive(true);
            GPUtoggle.isOn = false;
        }
        else
        {
            GPUtoggle.isOn = true;
        }
        
    }
    void GPUclicked()
    {
        if (GPUtoggle.isOn)
        {
            CPUplane.SetActive(false);
            GPUplane.SetActive(true);
            CPUtoggle.isOn = false;
        }
        else
        {
            CPUtoggle.isOn = true;
        }
    }
}
