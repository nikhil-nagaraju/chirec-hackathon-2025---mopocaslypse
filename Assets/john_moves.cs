using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class john_moves : MonoBehaviour
{
    // Start is called before the first frame update
    public Rigidbody rb;
    public float speed, rotspeed;
    public GameObject youlose;
    bool check = false;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (!check)
        {
            if (Input.GetKey(KeyCode.W))
            {
                rb.AddForce(transform.TransformDirection(Vector3.forward * speed));
                rb.velocity = Vector3.ClampMagnitude(rb.velocity, speed);
            }
            if (Input.GetKey(KeyCode.S))
            {
                rb.AddForce(transform.TransformDirection(Vector3.back * speed));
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
            if (Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.S) || Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.D))
            {
                rb.velocity = Vector3.zero;
            }

        } else
        {
            gameObject.transform.position = new Vector3(-5, -5, -5);
        }
    }
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.name.Contains("trashmob"))
        {
            youlose.SetActive(true);
            check = true;
        }
    }


}
