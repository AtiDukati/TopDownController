using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyScript : MonoBehaviour
{

    public NavMeshAgent thisEnemy;
    public Transform player;

    //public float speed = 3.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        player = GameObject.FindGameObjectWithTag("Player").transform;
        thisEnemy = GetComponent<NavMeshAgent>();
        //thisEnemy.speed = speed;
    }

    // Update is called once per frame
    void Update()
    {
        thisEnemy.SetDestination(player.position);

    }
}
