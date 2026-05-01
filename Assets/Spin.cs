using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Spin : MonoBehaviour
{
    public float speed = 0.3f;
    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, speed, 0, Space.World);
    }
}
