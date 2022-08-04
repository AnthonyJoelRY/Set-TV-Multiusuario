using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColisiobadorInterruptor : MonoBehaviour
{
    public GameObject PanelInterruptor;
    public GameObject puntoRefInterruptor;
    bool estado = false;
    private void OnTriggerEnter(Collider other)
    {
        if (estado != true)
        {
            if (other.gameObject.tag == "Player")
            {

                PanelInterruptor.SetActive(true);
                Time.timeScale = 0;
                estado = true;
            }
        }
    }

    public void cerrarPanel()
    {
        Time.timeScale = 1;
        PanelInterruptor.SetActive(false);
        puntoRefInterruptor.SetActive(false);
    }
}
