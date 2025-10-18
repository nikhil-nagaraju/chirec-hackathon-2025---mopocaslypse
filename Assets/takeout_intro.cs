using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class takeout_intro : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject img, txt;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.Space))
        {
            img.SetActive(false);
            txt.SetActive(false);
        }
    }
}
