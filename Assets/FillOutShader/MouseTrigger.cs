using UnityEngine;
using System.Collections;

public class MouseTrigger : MonoBehaviour
{

    public Material material;
    private Vector2 mousePos;

    // Update is called once per frame
    void Update()
    {
        FollowMouse();
        if (Input.GetMouseButtonDown(0))
        {
            material.SetVector("_MousePos", new Vector4(mousePos[0], mousePos[1], 0, 0));
            Debug.Log(mousePos);
        }
           
        

    }

    void FollowMouse()
    {
        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hit))
        {
            mousePos  = new Vector2(hit.textureCoord.x, hit.textureCoord.y);
        }
    }
}