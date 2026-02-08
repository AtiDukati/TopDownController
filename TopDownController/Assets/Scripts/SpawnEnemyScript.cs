using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Tooltip("Prefab to spawn")]
    public GameObject prefab;

    [Tooltip("Exactly 4 spawn points (assign in Inspector)")]
    public Transform[] spawnPoints = new Transform[4];

    [Tooltip("Seconds between spawn cycles")]
    public float spawnInterval = 2f;

    [Tooltip("If true: spawn at ALL spawn points each interval. If false: spawn one per interval.")]
    public bool spawnAtAllPoints = true;

    [Tooltip("When not spawning at all points, choose spawn point randomly")]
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
            if (prefab != null && spawnPoints != null && spawnPoints.Length > 0)
            {
                if (spawnAtAllPoints)
                {
                    for (int i = 0; i < spawnPoints.Length; i++)
                    {
                        var p = spawnPoints[i];
                        if (p == null) continue;
                        Instantiate(prefab, p.position, p.rotation);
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

                    if (p != null) Instantiate(prefab, p.position, p.rotation);
                }
            }
            yield return wait;
        }
    }
}