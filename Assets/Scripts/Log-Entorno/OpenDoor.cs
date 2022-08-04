using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenDoor : MonoBehaviour
{
   
    public float smooth = 2.0f;
    [SerializeField]
    private float DoorOpenAngle = -90.0f;
 
    public bool enter;
    private Vector3 defaultRot;
    private Vector3 openRot;
    // Start is called before the first frame update
    void Start()
    {
        //Inicializamos nuestro vector para obtener en la posisicion inicial
        defaultRot = transform.eulerAngles;
        // Obtenemos nuestro objetos en la posiscion que se encuentra  en x, y y z
        openRot = new Vector3(defaultRot.x, defaultRot.y + DoorOpenAngle, defaultRot.z);
        print("Esta es la apertura desde el start" +openRot);
        print("Esta es el default desde el start"+defaultRot);
    }

    // Update is called once per frame
    void Update()
    {
        
        if (enter)
        {
            //Open door
            //rotamos nuestra puerta para abrirla
            print("Esta es la apertura desde el update" + openRot);
            print("Esta es el default desde el updtae" + defaultRot);
            transform.eulerAngles = Vector3.Slerp(transform.eulerAngles, openRot, Time.deltaTime * smooth);

            Debug.Log("Ejecutando.......................");
        }
        else
        {
            //Close door
            //Se  vuelve el objeto a la posicion inicial
            transform.eulerAngles = Vector3.Slerp(transform.eulerAngles, defaultRot, Time.deltaTime * smooth);
            Debug.Log("Salida.......................");
        }
    }
 

    public void rootdoorOpenorClose()
    {
    }
}
