using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlCanales : MonoBehaviour
{
    [SerializeField]
    private GameObject panel_Canales;
    private bool entro;
    [SerializeField]
    private EncenderCamaras[] encenderCamaras;
    [SerializeField]
    private Material[] pantallas;
    [SerializeField]
    private GameObject pantalla;
    [SerializeField]
    private GameObject[] nombre_canal;
    private Renderer render;
    // Start is called before the first frame update
    void Start()
    {
        render= pantalla.GetComponent<Renderer>();
        panel_Canales.SetActive(false);
        DesactivarNombres(false);
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyUp(KeyCode.Alpha1) && entro)
        {
               activarPantallas(0);
         }
        else if (Input.GetKeyUp(KeyCode.Alpha2) && entro)
        {
            activarPantallas(1);
        }
        else if (Input.GetKeyUp(KeyCode.Alpha3) && entro)
        {
            activarPantallas(2);
        }
        else if (Input.GetKeyUp(KeyCode.Alpha4) && entro)
        {
            activarPantallas(3);
        }
        



    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            panel_Canales.SetActive(true);
            entro = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            panel_Canales.SetActive(false);
            entro = false;
        }
    }
    private  void DesactivarNombres(bool estado)
    {
        foreach (GameObject nombreCamera in nombre_canal)
        {
            nombreCamera.SetActive(estado);
        }
    }
    private void activarPantallas(int value)
    {
        DesactivarNombres(false);
        if (encenderCamaras[value].getEncnder())
        {
            nombre_canal[value].SetActive(true);
            render.material = pantallas[value];
        }
        else
        {
            render.material = pantallas[4];
            nombre_canal[value].SetActive(true);
        }
    }
}
