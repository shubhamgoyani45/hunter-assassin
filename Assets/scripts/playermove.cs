using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playermove : MonoBehaviour
{
    CharacterController controller;
    float speed = 5f;
    Vector3 movement;
    public Transform playermodel;
    Animator animator;
    
    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        movement = new Vector3(x, 0, z);
        if(x!=0||z!=0)
        {
            Quaternion rotation = Quaternion.LookRotation(movement);
            playermodel.rotation = Quaternion.Slerp(playermodel.transform.rotation,rotation,speed*Time.deltaTime);
        }

        if (Input.GetButton("Fire1"))
        {
            animator.SetBool("isfire", true);
            StartCoroutine(attack());
                        
        }
        controller.Move(movement*speed*Time.deltaTime);
        animator.SetFloat("speed",Mathf.Abs(Input.GetAxis("Horizontal")) + Mathf.Abs(Input.GetAxis("Vertical")));
    }

    IEnumerator attack()
    {
        yield return new WaitForSeconds(0.6f);
        animator.SetBool("isfire", false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "move")
        {
            enmyai ai = other.gameObject.GetComponentInChildren<enmyai>();
            ai.follow();
        }
    }
}
