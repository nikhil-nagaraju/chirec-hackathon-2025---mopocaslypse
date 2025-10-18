using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class boss_attack : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        health = maxhealth;
        canvas_text.GetComponent<Text>().text = $"Boss health: {health}";
    }
    public GameObject target, canvas_text, youwin, youlose;
    public int maxhealth = 20;
    int health;
    
    // Update is called once per frame
    void Update()
    {
        if(health == 0)
        {
            target.transform.position = new Vector3(-5, -5, -5);
            youwin.SetActive(true);
            

        }
        
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == target) {
            target.transform.position = new Vector3(-5, -5, -5);
            youlose.SetActive(true);
            
        }
    }
    void OnMouseDown()
    {
        health--;
        canvas_text.GetComponent<Text>().text = $"Boss health: {health}";
    }
}
