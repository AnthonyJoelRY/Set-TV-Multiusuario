using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LucesTramotaCTRL : MonoBehaviour
{
    [SerializeField]
    private Light[] listLuces;
    [SerializeField]
    private Renderer[] listRenderers;
    [SerializeField]
    private GameObject[] check;
    [SerializeField]
    private bool[] listEncendidos;
    [SerializeField]
    private GameObject panel_rotacion;
    public GameObject panelControlLuzTramoya;
    private bool enter,interactuar;
    public GameObject Mensaje;

    public GameObject CamaraPriPer;
    public GameObject CamaraTerPEr;
    

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(enter && Input.GetKeyDown(KeyCode.E))
        {
            Mensaje.SetActive(false);
            interactuar = !interactuar;
            if (interactuar)
            {
                panel_rotacion.SetActive(true);
                panelControlLuzTramoya.SetActive(true);
            }
            else
            {
                panel_rotacion.SetActive(false);
                panelControlLuzTramoya.SetActive(false);
            }

        }
     
        if(interactuar && Input.GetKeyDown(KeyCode.Alpha1))
        {
            encenderLuz(0);
        }else if(interactuar && Input.GetKeyDown(KeyCode.Alpha2)){
            encenderLuz(1);
        }else if(interactuar && Input.GetKeyDown(KeyCode.Alpha3))
        {
            encenderLuz(2);
        }
        else if (interactuar && Input.GetKeyDown(KeyCode.Alpha4))
        {
            encenderLuz(3);
        }
        else if (interactuar && Input.GetKeyDown(KeyCode.Alpha5))
        {
            encenderLuz(4);
        }
        else if (interactuar && Input.GetKeyDown(KeyCode.Alpha6))
        {
            encenderLuz(5);
        }
        else if (interactuar && Input.GetKeyDown(KeyCode.Alpha7))
        {
            encenderLuz(6);
        }

    }

    private void OnGUI()
    {
        if (enter)
        {

            //GUI.Label(new Rect(Screen.width / 2 - 75, Screen.height - 100, 250, 50), "Presione 'E' para interactuar con el monitor");
            //Mensaje.SetActive(true);

        }


    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            enter = true;
            Mensaje.SetActive(true);
            
            CamaraPriPer.SetActive(true);
            CamaraTerPEr.SetActive(false);
        }
    }

    public void encenderLuz(int value)
    {
        listEncendidos[value] = !listEncendidos[value];
        if (listEncendidos[value])
        {
            listLuces[value].gameObject.SetActive(true);
            listRenderers[value].enabled = true;
            check[value].SetActive(true);
        }
        else
        {
            listLuces[value].gameObject.SetActive(false);
            listRenderers[value].enabled = false;
            check[value].SetActive(false);
        }
        
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            enter = false;
            panel_rotacion.SetActive(false);
            panelControlLuzTramoya.SetActive(false);
            Mensaje.SetActive(false);

            CamaraPriPer.SetActive(false);
            CamaraTerPEr.SetActive(true);
        }
    }
}
