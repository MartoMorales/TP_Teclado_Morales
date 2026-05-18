using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyboardManager : MonoBehaviour
{
    public Key[] keys;
    // Start is called before the first frame update
    void Start()
    {
        keys = GameObject.FindObjectsOfType<Key>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    void Numero() {
      if(GetKeyDown(keyCode.Space))
   
     {   Random rnd = new Random();
    int tecla = rnd.Next(0, 26);
}
        return tecla;

    }
    void Destruir()
    {
        Numero();
            Destroy(keys[tecla]);
    }
}

