using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    public bool isMoving = false;
    public GameObject targetPrefab;
    public float minMass = 0.5f;
    public float maxMass = 3f;
    public float minRadius = 0.5f;
    public float maxRadius = 0.8f;
    public float minSpeed = 2f;
    public float maxSpeed = 8f;
    public Vector3 spawnAreaSize = new Vector3(10f, 0f, 10f);


    void Start()
    {
        SpawnTarget();
    }

    void SpawnTarget()
    {
        Vector3 spawnPosition = GetRandomSpawnPosition();
        GameObject target = Instantiate(targetPrefab, spawnPosition, Quaternion.identity);

        float radius = Random.Range(minRadius, maxRadius);
        target.transform.localScale = Vector3.one * radius;

        if (isMoving)
        {
            Rigidbody rb = target.GetComponent<Rigidbody>();

            rb.mass = Random.Range(minMass, maxMass);

            Vector3 randomDirection = new Vector3(Random.Range(-1f, 1f), 0f, 0f).normalized;
            float speed = Random.Range(minSpeed, maxSpeed);
            rb.AddForce(randomDirection * speed);
        }

        Target targetComponent = target.GetComponent<Target>();
        targetComponent.OnDestroyed += OnTargetDestroyed;
    }

    Vector3 GetRandomSpawnPosition()
    {
        float randomX = Random.Range(-spawnAreaSize.x / 2f, spawnAreaSize.x / 2f);
        float randomY = Random.Range(-spawnAreaSize.y / 2f, spawnAreaSize.y / 2f);
        float randomZ = Random.Range(-spawnAreaSize.z / 2f, spawnAreaSize.z / 2f);

        return transform.position + new Vector3(randomX, randomY, randomZ);
    }

    void OnTargetDestroyed()
    {
        SpawnTarget();
    }
    
    void OnDrawGizmos()
    {
        
        Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
        Gizmos.DrawCube(transform.position, spawnAreaSize);
        
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, spawnAreaSize);
    }
}
