using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlPaneles : MonoBehaviour
{
    public GameObject panelBienvenida;
    public GameObject panelInfoParticulas;
    public LogicaPersonaje1 fpcont;

    // Start is called before the first frame update
    void Start()
    {
        panelBienvenida.SetActive(true);
        fpcont.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void botonSalirBienvenida()
    {
        panelBienvenida.SetActive(false);
        panelInfoParticulas.SetActive(true);
        //Time.timeScale = 1;
    }
    public void botonCerrarTodo(){
        panelInfoParticulas.SetActive(false);
        fpcont.enabled = true;
    }
}
