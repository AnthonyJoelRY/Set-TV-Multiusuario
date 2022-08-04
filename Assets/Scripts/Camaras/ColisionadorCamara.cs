using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ColisionadorCamara : MonoBehaviour
{
    public GameObject panelCamara;
    public GameObject panelCamara1;
    public GameObject panelCamara2;
    public GameObject puntoRefCamara;
    //public PlayerMovement fpcont;
    private bool estadoPanel = false;
    private void OnTriggerEnter(Collider other)
    {
        if (!estadoPanel)
        {
            if (other.gameObject.tag == "Player")
            {

                panelCamara.SetActive(true);
                //fpcont.enabled = false;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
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
        //fpcont.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        estadoPanel = true;
        panelCamara2.SetActive(false);

    }
}
