using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    [Header("Настройки мишеней")]
    [SerializeField] private GameObject _targetPrefab;
    [SerializeField] private int _maxTargets = 5;
    [SerializeField] private float _spawnInterval = 3f;
    [SerializeField] private Vector3 _spawnArea = new Vector3(10, 5, 10);

    [Header("Случайные параметры мишеней")]
    [SerializeField] private float _minMass = 0.3f;
    [SerializeField] private float _maxMass = 2f;
    [SerializeField] private float _minRadius = 0.2f;
    [SerializeField] private float _maxRadius = 0.5f;
    [SerializeField] private float _minSpeed = 2f;
    [SerializeField] private float _maxSpeed = 8f;

    private float _spawnTimer;

    private void Update()
    {
        _spawnTimer += Time.deltaTime;

        if (_spawnTimer >= _spawnInterval && CountTargets() < _maxTargets)
        {
            SpawnTarget();
            _spawnTimer = 0f;
        }
    }

    private void SpawnTarget()
    {
        Vector3 spawnPos = new Vector3(
            Random.Range(-_spawnArea.x, _spawnArea.x),
            Random.Range(2, _spawnArea.y),
            Random.Range(-_spawnArea.z, _spawnArea.z)
        );

        GameObject target = Instantiate(_targetPrefab, spawnPos, Random.rotation);
        target.tag = "Target";


        float mass = Random.Range(_minMass, _maxMass);
        float radius = Random.Range(_minRadius, _maxRadius);
        float speed = Random.Range(_minSpeed, _maxSpeed);

        Rigidbody rb = target.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.mass = mass;

            Vector3 randomDirection = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized;
            rb.velocity = randomDirection * speed;
        }

 
        target.transform.localScale = Vector3.one * (radius * 2f);

        ScoreManager scoreManager = FindObjectOfType<ScoreManager>();
        if (scoreManager != null)
        {
            scoreManager.RegisterTargetSpawned();
        }

        Debug.Log($"Создана мишень: m={mass:F2}, r={radius:F2}, speed={speed:F2}");
    }

    private int CountTargets()
    {
        return GameObject.FindGameObjectsWithTag("Target").Length;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, _spawnArea * 2);
    }
}