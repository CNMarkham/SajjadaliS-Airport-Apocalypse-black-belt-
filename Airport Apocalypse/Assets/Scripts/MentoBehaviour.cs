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
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width/2f, Screen.height/2f, 0));
        RaycastHit hit;

            Debug.DrawLine(ray.origin, ray.direction*30, Color.red);
        //if (Physics.Raycast(ray, out hit, 100))
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
