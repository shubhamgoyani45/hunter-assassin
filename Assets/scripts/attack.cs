using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class attack : MonoBehaviour
{
    public Text scoretxt;
    int score;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag=="enemy")
        {
            score++;
            scoretxt.text = score.ToString();
            Destroy(other.transform.parent.gameObject);
            Destroy(other.gameObject);
        }
    }
}
