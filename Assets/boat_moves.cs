using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class boat_moves : MonoBehaviour
{
    // Start is called before the first frame update
    public Rigidbody rb;
    public float speed, rotspeed;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
        {
            rb.AddForce(transform.TransformDirection(Vector3.forward * speed));
            rb.velocity = Vector3.ClampMagnitude(rb.velocity, speed);
        }
        
       
        if (Input.GetKey(KeyCode.A))
        {
            transform.Rotate(new Vector3(0, -rotspeed));
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.Rotate(new Vector3(0, rotspeed));
        }
        

    }
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.name.Contains("trashmob"))
        {
            Destroy(gameObject);
        }
    }


}
