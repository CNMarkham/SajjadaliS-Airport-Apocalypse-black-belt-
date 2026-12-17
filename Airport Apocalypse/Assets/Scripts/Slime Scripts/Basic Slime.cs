using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BasicSlime : MonoBehaviour
{
    public NavMeshAgent agent;
    public GameObject Mike;
    public float MaxHP;
    public float HP;
    public float Damage;
    public Rigidbody rb;
    


    // Start is called before the first frame update
    void Start()
    {
        Mike = GameObject.FindGameObjectWithTag("Player");
        HP = MaxHP;
    }

    // Update is called once per frame
    void Update()
    {
        agent.destination = Mike.transform.position;

        if (HP <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Mento(Clone)")
        {
            HP -= 2;
        }

        if (collision.gameObject.name == "VolaMix Mento(Clone)")
        {
            HP -= 5;
        }

        if (collision.gameObject.CompareTag("Player"))
        {
            Mike.GetComponent<MikeMovement>().MikeHP -= Damage;
        }
    }



}
