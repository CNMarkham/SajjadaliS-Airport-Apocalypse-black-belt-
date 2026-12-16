
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class VolaMixBehaviour : MonoBehaviour
{

    public bool CanShoot;
    public GameObject Mento;

    // Start is called before the first frame update
    void Start()
    {
        CanShoot = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0) && CanShoot)
        {
            FireMento();

            CanShoot = false;
            Invoke("ReadyToFireAgain", 0.75f);

        }
    }

    public void FireMento()
    {
        GameObject bullet = Instantiate(Mento, transform.position, transform.rotation);
        //rb.addforce
    }

    public void ReadyToFireAgain()
    {
        CanShoot = true;
    }
}

