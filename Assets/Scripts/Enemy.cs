using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public float speed;
    public float health;
    public float defense;
    protected NavMeshAgent agent;
    protected Transform player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
       FollowPlayer();
    }

    protected void FollowPlayer()
    {
        if (agent != null && agent.isOnNavMesh)
            agent.SetDestination(player.position);
    }
}
