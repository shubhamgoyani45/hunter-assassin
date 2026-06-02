using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class enmyai : MonoBehaviour
{
    NavMeshAgent agent;
    bool ismove;
    public Transform player;
    Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (ismove)
        {
            agent.SetDestination(player.position);
            animator.SetFloat("iswalk", agent.velocity.magnitude);
        }
    }

    public void follow()
    {
        ismove = true;
    }
}
