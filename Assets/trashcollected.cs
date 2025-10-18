using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class trashcollected : MonoBehaviour
{
    // Start is called before the first frame update
    public Animator an;
    public GameObject textcomp;
    void Start()
    {
        
    }
   /* void OnMouseDown()
    {
        Debug.Log(gameObject.name + " was clicked!");
        gameObject.SetActive(false);
    }
    */
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Left mouse button
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                Debug.Log("Clicked on: " + hit.collider.name);
                //sound here
                if (hit.collider.gameObject.name.Contains("trash"))
                {
                    Destroy(hit.collider.gameObject);
                    int score = textcomp.GetComponent<Text>().text[12] - '0';
                    textcomp.GetComponent<Text>().text = "remaining = " + Convert.ToString(score - 1);
                }
            }
            an.Play("mopanimation", 0, 0f);
        }
        


    }
}
