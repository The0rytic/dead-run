using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    [Header("Zombie Prefabs")]
    public GameObject walkerPrefab;
    public GameObject runnerPrefab;
    public GameObject bloaterPrefab;

    [Header("Spawn Points")]
    public Transform[] leftSpawnPoints;
    public Transform[] rightSpawnPoints;

    [Header("Spawn Settings")]
    public int baseMaxZombiesPerWave = 300; // buat testing, sementara nanti diganti
    public float baseSpawnInterval = 2f;

    private Transform player;
    private float spawnTimer = 0f;
    private int currentZombieCount = 0;

    private float gameTimer = 0f;
    public int currentWave = 1;
    public int score = 0;
    private int zombiesSpawnedThisWave = 0;
    private int zombiesKilledThisWave = 0;
    private int maxZombiesThisWave;
    public WaveAnnouncementUI waveUI;
    private bool isGameOver = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        spawnTimer = baseSpawnInterval;
        StartWave(1);
    }

    void Update()
    {
        if (player == null) return;
        if (isGameOver) return;

        gameTimer += Time.deltaTime;

        // Pindah wave hanya kalau semua zombie sudah di-spawn DAN semua sudah mati
        bool semuaSudahDiSpawn = zombiesSpawnedThisWave >= maxZombiesThisWave;
        bool semuaSudahMati = zombiesKilledThisWave >= maxZombiesThisWave;

        if (semuaSudahDiSpawn && semuaSudahMati && WordPuzzleManager.Instance.IsCurrentLetterCollected())
        {
            NextWave();
        }

        // Spawn zombie selama masih ada sisa kuota wave ini
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f && zombiesSpawnedThisWave < maxZombiesThisWave)
        {
            SpawnZombie();
            spawnTimer = GetSpawnInterval();
        }
    }

    public void StartWave(int wave)
    {
        currentWave = wave;
        zombiesSpawnedThisWave = 0;
        zombiesKilledThisWave = 0;
        maxZombiesThisWave = baseMaxZombiesPerWave+ (wave * 10); // tiap wave tambah 10 zombie

        if (wave > 1) WordPuzzleManager.Instance.OnNextWave();

        if (waveUI != null) waveUI.ShowWave(wave);

        FindObjectOfType<RuneSpawner>().SpawnRunes();
    }

    void NextWave()
    {
        if (currentWave < 6)
        {
            StartWave(currentWave + 1);
        }
        else
        {
            isGameOver = true; // tambah ini
            waveUI.ShowWinScreen(); // tambah ini
        }
    }

    void SpawnZombie()
    {
        Transform spawnPoint = GetSpawnPoint();
        if (spawnPoint == null) return;

        GameObject zombie = ChooseZombieType();
        if (zombie == null) return;

        Instantiate(zombie, spawnPoint.position, Quaternion.identity);
        currentZombieCount++;
        zombiesSpawnedThisWave++;
    }

    Transform GetSpawnPoint()
    {
        bool spawnLeft = Random.value > 0.5f;
        Transform[] pool = spawnLeft ? leftSpawnPoints : rightSpawnPoints;

        if (pool == null || pool.Length == 0)
        {
            return null;
        }

        return pool[Random.Range(0, pool.Length)];
    }

    GameObject ChooseZombieType()
    {
        float roll = Random.value;

        switch (currentWave)
        {
            case 1: // 70% walker, 30% runner
                if (roll < 0.7f) return walkerPrefab;
                else return runnerPrefab;

            case 2: // 50% walker, 50% runner
                if (roll < 0.5f) return walkerPrefab;
                else return runnerPrefab;

            case 3: // 40% walker, 35% runner, 25% bloater
                if (roll < 0.40f) return walkerPrefab;
                else if (roll < 0.75f) return runnerPrefab;
                else return bloaterPrefab;

            case 4: // 35% walker, 30% runner, 35% bloater
                if (roll < 0.35f) return walkerPrefab;
                else if (roll < 0.65f) return runnerPrefab;
                else return bloaterPrefab;

            case 5: // 25% walker, 40% runner, 35% bloater
                if (roll < 0.25f) return walkerPrefab;
                else if (roll < 0.65f) return runnerPrefab;
                else return bloaterPrefab;

            case 6: // 20% walker, 35% runner, 45% bloater
                if (roll < 0.20f) return walkerPrefab;
                else if (roll < 0.55f) return runnerPrefab;
                else return bloaterPrefab;

            default:
                return walkerPrefab;
        }
    }

    float GetSpawnInterval()
    {
        // spawn makin cepat tiap wave
        return Mathf.Max(baseSpawnInterval - (currentWave * 0.2f), 0.3f);
    }

    public void OnZombieDied()
    {
        currentZombieCount--;
        zombiesKilledThisWave++;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        if (leftSpawnPoints != null)
            foreach (Transform t in leftSpawnPoints)
                if (t != null) Gizmos.DrawWireSphere(t.position, 0.5f);

        Gizmos.color = Color.red;
        if (rightSpawnPoints != null)
            foreach (Transform t in rightSpawnPoints)
                if (t != null) Gizmos.DrawWireSphere(t.position, 0.5f);
    }
}