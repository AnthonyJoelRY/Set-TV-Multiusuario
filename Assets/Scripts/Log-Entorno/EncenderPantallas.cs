using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EncenderPantallas : MonoBehaviour
{
    [SerializeField]
    private GameObject pantalla;
    [SerializeField]
    private EncenderCamaras encendidoCamera;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (encendidoCamera.getEncnder())
        {
            pantalla.SetActive(true);
        }
        else
        {
            pantalla.SetActive(false);
        }
    }
}
