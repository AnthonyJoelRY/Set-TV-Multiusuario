using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Colisionador_Lampara : MonoBehaviour
{
    public GameObject panelLampara;
    public GameObject panelLampara1;
    public GameObject panelLampara2;
    public GameObject puntoRefLampara;
    private bool estadoPanel2 = false;
    private void OnTriggerEnter(Collider other)
    {
        if (!estadoPanel2)
        {
            if (other.gameObject.tag == "Player")
            {

                panelLampara.SetActive(true);
                Time.timeScale = 0;
                puntoRefLampara.SetActive(false);
            }
        }
    }
    public void cerrarPanel()
    {
        panelLampara.SetActive(false);
        panelLampara1.SetActive(true);

    }

    public void cambiarPanel1()
    {
        panelLampara1.SetActive(false);
        panelLampara2.SetActive(true);

    }

    public void cerrarUltPanel()
    {
        Time.timeScale = 1;
        estadoPanel2 = true;
        panelLampara2.SetActive(false);

    }
}
