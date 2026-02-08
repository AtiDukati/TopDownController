using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform[] spawnPoints = new Transform[4];
    public float spawnInterval = 2f;
    public bool spawnAtAllPoints = true;
    public bool randomWhenSingle = false;
    private int nextIndex = 0;
    private Coroutine loop;

    private void OnEnable()
    {
        if (loop == null) loop = StartCoroutine(SpawnLoop());
    }

    private void OnDisable()
    {
        if (loop != null) { StopCoroutine(loop); loop = null; }
    }

    private IEnumerator SpawnLoop()
    {
        var wait = new WaitForSeconds(spawnInterval);
        while (true)
        {
            if (enemyPrefab != null && spawnPoints != null && spawnPoints.Length > 0)
            {
                if (spawnAtAllPoints)
                {
                    for (int i = 0; i < spawnPoints.Length; i++)
                    {
                        var p = spawnPoints[i];
                        if (p == null) continue;
                        Instantiate(enemyPrefab, p.position, p.rotation);
                    }
                }
                else
                {
                    Transform p = null;
                    if (randomWhenSingle)
                        p = spawnPoints[Random.Range(0, spawnPoints.Length)];
                    else
                    {
                        p = spawnPoints[nextIndex % spawnPoints.Length];
                        nextIndex++;
                    }

                    if (p != null) Instantiate(enemyPrefab, p.position, p.rotation);
                }
            }
            yield return wait;
        }
    }
}
