using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PincheScript : MonoBehaviour
{
    public float  rotationSpeed = 0f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space)){
            rotationSpeed = 2f; 
        }
        transform.Rotate(0,rotationSpeed,0);
    }
}
