using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColisonadorControlesSilla : MonoBehaviour
{
    public GameObject panelCtrlSilla;
    public GameObject puntoRefCamara;
    private bool estadoPanel4 = false;
    public LogicaPersonaje1 fpcont;
    

    private void OnTriggerEnter(Collider other)
    {
        if (!estadoPanel4)
        {
            if (other.gameObject.tag == "Player")
            {

                panelCtrlSilla.SetActive(true);
                fpcont.enabled = false;
                Time.timeScale = 0;
                puntoRefCamara.SetActive(false);
            }
        }
        
    }
    
    public void cerrarPanel()
    {
        panelCtrlSilla.SetActive(false);
        fpcont.enabled = true;
        estadoPanel4 = true;
        Time.timeScale = 1;
    }
}
