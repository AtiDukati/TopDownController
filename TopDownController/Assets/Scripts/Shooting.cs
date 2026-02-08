using UnityEngine;

public class Shooting : MonoBehaviour
{
    private InputListener inputListener;
    public Transform spawnPoint;
    public GameObject bulleetPrefab;

    [Header("Fire settings")]
    public float fireRate = 10f; // shots per second
    public float bulletSpeed = 500f;

    private float nextFireTime;

    private void Awake()
    {
        //inputListener = GetComponent<InputListener>();
        
    }

    void OnEnable()
    {
        //inputListener = GetComponent<InputListener>();
    }

    void Update()
    {
        // if (inputListener.isShooting)
        // {
        //     Shoot();
        //     nextFireTime = Time.time + 1f / fireRate;
        // }
    }

    public void Shoot()
    {
        Debug.Log("Bang!");
        // Raycast / spawn bullet / play sound here
        GameObject newBullet = Instantiate(bulleetPrefab, spawnPoint.position, spawnPoint.rotation);
        newBullet.GetComponent<Rigidbody>().AddForce(spawnPoint.forward * bulletSpeed, ForceMode.Impulse);
        Destroy(newBullet, 5f);
    }
}
