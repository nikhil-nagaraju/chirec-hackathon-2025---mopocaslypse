using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class boat_clicked : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public GameObject camera, canvas_text, camera1, camera2;
    public GameObject[] mobs2, mobs3;
    public int level;
    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnMouseDown()
    {
        if (canvas_text.GetComponent<Text>().text == "remaining = 0")
        {
            if (level == 1)
            {
                camera.SetActive(false);
                camera1.SetActive(true);
                foreach (GameObject go in mobs2) { 
                    go.SetActive(true);
                }
                canvas_text.GetComponent<Text>().text = "remaining = 3";
            }
            if (level == 2)
            {
                camera1.SetActive(false);
                camera2.SetActive(true);
                foreach (GameObject go in mobs3)
                {
                    go.SetActive(true);
                }
            }
        }
    }
}
