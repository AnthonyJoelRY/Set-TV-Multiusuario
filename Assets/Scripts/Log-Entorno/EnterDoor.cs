using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnterDoor : MonoBehaviour
{
    public OpenDoor abriPuertas;
    private AudioSource sourceAudio;
    public GameObject door;
    public AudioClip openDoor;
    public AudioClip closeDoor;
    // Start is called before the first frame update
    void Start()
    {
        sourceAudio = door.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {

        if (other.tag == "Player")
        {
            abriPuertas.enter = true;
            abriPuertas.smooth = 4.0f;
            //Establecemos el sonido para abrir la puerta
            sourceAudio.clip = openDoor;
            sourceAudio.Play();
            Debug.Log("Entro");
        }
    }
    private void OnTriggerExit(Collider other)
    {

        if (other.tag == "Player")
        {
            abriPuertas.enter = false;
            abriPuertas.smooth = 6.0f;
            //Establecemos el sonido para cerrar la puerta
            sourceAudio.clip = closeDoor;
            sourceAudio.Play();
            Debug.Log("Salio");
        }
    }
}
