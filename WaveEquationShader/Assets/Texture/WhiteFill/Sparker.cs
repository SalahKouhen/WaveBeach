using UnityEngine;
using System.Collections;

public class Sparker : MonoBehaviour
{

    public Material material;

    // Update is called once per frame
    void Update()
    {

        //Vector3 mouse = Input.mousePosition;
        //mouse.z = transform.position.z;
        material.SetVector("_StartPoint", new Vector4(0,0,0,0)
            //Camera.main.ScreenToWorldPoint(mouse)
        );
    }
}
