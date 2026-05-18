using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    public KeyCode keyCode;
    void Update()
    {
        ApretarTecla(keyCode);
    }
    
    void OnMouseDown(){
        transform.Translate(0,-0.6f,0); 
    }
    void OnMouseUp()
    {
        transform.Translate(0, 0.6f, 0);
    }
    void ApretarTecla(KeyCode keyCode)
    {
        
        if (Input.GetKeyDown(keyCode))
        {
            transform.Translate(0, -0.6f, 0);
        }
        if(Input.GetKeyUp(keyCode))
        {
                       transform.Translate(0, 0.6f, 0);
        }    
    }
}
