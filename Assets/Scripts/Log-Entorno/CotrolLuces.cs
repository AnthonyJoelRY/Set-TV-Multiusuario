using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CotrolLuces : MonoBehaviour
{
        public bool dentro;
        public Light L_tripodes;
        public bool encender;
    

        // Update is called once per frame
        void Update()
        {

            if (Input.GetKeyDown("e") && dentro)
            {
            encender = !encender;
            L_tripodes.gameObject.SetActive(encender);
            }


        }
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            dentro = true;

            
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            dentro = false;


        }
    }

}
