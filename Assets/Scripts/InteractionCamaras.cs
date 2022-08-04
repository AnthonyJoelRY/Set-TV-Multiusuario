using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InteractionCamaras : MonoBehaviour
{
    [SerializeField] public GameObject cubo;
    [SerializeField] public Transform tripode_posicion;
    [SerializeField] public Rigidbody rigiTripode;
    [SerializeField]

    private bool activo;
    [SerializeField]
    private GameObject panel_mano;
    [SerializeField]
    public Image uiImagen_mano;
    [SerializeField]
    private bool isMine;

    void Start()
    {
        panel_mano.SetActive(false);

        //uiImagen_mano = GameObject.Find("Image_mano").GetComponent<Image>();
    }
    void Update()


    {

        if (activo == true)
        {
            if (Input.GetKey(KeyCode.L))
            {
                levantarObjeto();
                //panel_manoA.SetActive(false);
                //panel_manoC.SetActive(true);
                uiImagen_mano.sprite = Resources.Load<Sprite>("Sprites/manocerrada");
            }

        }

        if (Input.GetMouseButtonDown(1))
        {
            dejarObjeto();
            //panel_manoC.SetActive(false);
            //panel_manoA.SetActive(true);
            uiImagen_mano.sprite = Resources.Load<Sprite>("Sprites/manoabierta");
        }


    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            //isMine = other.GetComponent<LogicaMovimiento>().photonView.IsMine;
            tripode_posicion = other.gameObject.transform.Find("GameObject/HandpointC");

            activo = true;
            panel_mano.SetActive(true);


        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {

            activo = false;
            tripode_posicion = null;
            panel_mano.SetActive(false);
            /*
            if (Input.GetMouseButtonDown(1))
            {
                panel_manoC.SetActive(false);
                panel_manoA.SetActive(true);
            }*/
        }
    }


    void levantarObjeto()
    {
        cubo.transform.SetParent(tripode_posicion);
    }

    void dejarObjeto()
    {
        cubo.transform.SetParent(null);
        //cubo.GetComponent<Rigidbody>().useGravity = true;rigidbody.AddForce (0, 10, 0);


    }
}
