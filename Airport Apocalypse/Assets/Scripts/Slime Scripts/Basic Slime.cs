using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BasicSlime : MonoBehaviour
{
    public NavMeshAgent agent;
    public GameObject Mike;


    // Start is called before the first frame update
    void Start()
    {
        Mike = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        agent.destination = Mike.transform.position;
    }
}
