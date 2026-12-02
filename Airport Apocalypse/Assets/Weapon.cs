using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public List<GameObject> weapons;
    // Start is called before the first frame update
    void Start()
    {
        GenerateWeaponList();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void GenerateWeaponList()
    {
        Transform[] allTransforms = GetComponentsInChildren<Transform>();

        for (int i = 0; i < allTransforms.Length; i++)
        {
            weapons[i] = allTransforms[i].gameObject;
        }
    }
}
