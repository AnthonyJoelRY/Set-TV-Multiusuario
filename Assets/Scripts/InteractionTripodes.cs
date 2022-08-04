using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InteractionTripodes : MonoBehaviour
{
    [SerializeField] public GameObject cubo;
    [SerializeField] public Transform tripode_posicion;
    [SerializeField] public Rigidbody rigiTripode;
    [SerializeField]
    private GameObject panel_interactionI;
    [SerializeField]
    private GameObject panel_interactionD;
    [SerializeField]
    private GameObject panel_mano;
    private bool activo;
    [SerializeField]
    public Image uiImagen_mano;

    [SerializeField]
    private bool isMine;

    void Start()
    {
        //panel_interactionI.SetActive(false);
        //panel_interactionD.SetActive(false);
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
            tripode_posicion = other.gameObject.transform.Find("GameObject/HandpointT");

            activo = true;
            //panel_interactionI.SetActive(true);
            //panel_interactionD.SetActive(true);
            panel_mano.SetActive(true);
            


        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            
            activo = false;
            tripode_posicion = null;
            // panel_interactionI.SetActive(false);
            //panel_interactionD.SetActive(false);
            panel_mano.SetActive(false);
            /*panel_manoA.SetActive(false);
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
        //cubo.transform.position = tripode_posicion.position;
        //cubo.GetComponent<Rigidbody>().isKinematic = true;
        
        
        //cubo.GetComponent<Rigidbody>().useGravity = true;
        //Destroy(cubo.GetComponent<Rigidbody>());
    }
  
    void dejarObjeto()
    {
        cubo.transform.SetParent(null);
        //cubo.AddComponent<Rigidbody>().useGravity = true;
        //cubo.AddComponent<Rigidbody>().isKinematic = false;
        //cubo.AddComponent<Rigidbody>().freezeRotation = true;
        
        
        //cubo.GetComponent<Rigidbody>().isKinematic = false;
        //cubo.GetComponent<Rigidbody>().useGravity = true;rigidbody.AddForce (0, 10, 0);


    }
}