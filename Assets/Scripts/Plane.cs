using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Plane : MonoBehaviour
{
    public GameObject centre;
    public float speed;
    void Start()
    {
        speed = 60;  
    }
    void Update()
    {
        transform.RotateAround(centre.transform.position,Vector3.forward, speed * Time.deltaTime);
    }
}
