using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
int tecla = 0;
    void OnMouseDown(){
        Debug.Log("Click en "+ gameObject.name);
        gameObject.name = ("Tecla"+tecla);
        tecla = tecla+1;
    }
}
