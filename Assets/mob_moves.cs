using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mob_moves : MonoBehaviour
{
    // Start is called before the first frame update
    public Rigidbody rb;
    public float speed;
    public GameObject target;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    
    // Update is called once per frame
    void Update()
    {
        transform.LookAt(target.transform);
        
        {

            rb.AddForce(transform.TransformDirection(Vector3.forward * speed));
            rb.velocity = Vector3.ClampMagnitude(rb.velocity, speed);
        }
        
        
    }
}
