using UnityEngine;
using UnityEngine.AI;

public class EnemyScript2 : MonoBehaviour
{
    public NavMeshAgent thisEnemy;
    public Transform player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        thisEnemy = GetComponent<NavMeshAgent>();
        
    }

    // Update is called once per frame
    void Update()
    {
        thisEnemy.SetDestination(player.position);
    }
}
