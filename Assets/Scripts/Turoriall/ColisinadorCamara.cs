using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColisinadorCamara : MonoBehaviour
{
    public GameObject panelCamara;
    public GameObject panelCamara1;
    public GameObject panelCamara2;
    public GameObject puntoRefCamara;
    private bool estadoPanel = false;
    private void OnTriggerEnter(Collider other)
    {
        if (!estadoPanel)
        {
            if (other.gameObject.tag == "Player")
            {

                panelCamara.SetActive(true);
                Time.timeScale = 0;
                puntoRefCamara.SetActive(false);
            }
        }
    }
    public void cerrarPanel()
    {
        panelCamara.SetActive(false);
        panelCamara1.SetActive(true);
    }

    public void cambiarPanel1()
    {
        panelCamara1.SetActive(false);
        panelCamara2.SetActive(true);

    }

    public void cerrarUltPanel()
    {
        Time.timeScale = 1;
        estadoPanel = true;
        panelCamara2.SetActive(false);

    }
}
