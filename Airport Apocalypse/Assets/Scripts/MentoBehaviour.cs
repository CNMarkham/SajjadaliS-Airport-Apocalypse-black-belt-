using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MentoBehaviour : MonoBehaviour
{

    public Rigidbody rb;
    public Vector3 target;  
    // Start is called before the first frame update
    void Start()
    {
        //Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        // RaycastHit hit;

        //Debug.DrawLine(ray.origin, ray.direction*30, Color.red);
        // Debug.Break();
        //if (Physics.Raycast(ray, out hit, 100))


        rb.velocity = transform.forward*30f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        Invoke("DEATH", 0.05f);
    }

    private void DEATH()
    {
        Destroy(gameObject);
    }
}
