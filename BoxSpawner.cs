using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxSpawner : MonoBehaviour
{
    public GameObject Box_Prefab;
    void Start()
    {
        SpawnBox();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SpawnBox()
    {
        GameObject obj = Instantiate(Box_Prefab);
        Vector3 temp = transform.position;
        temp.z = 0f; 
        obj.transform.position = temp;
    }
}
