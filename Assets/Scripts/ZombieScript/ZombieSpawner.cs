using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    [Header("Zombie Prefabs")]
    public GameObject walkerPrefab;
    public GameObject runnerPrefab;
    public GameObject bloaterPrefab;

    [Header("Boss Prefab")]
    public GameObject bossPrefab; // assign di Inspector

    [Header("Spawn Points")]
    public Transform[] leftSpawnPoints;
    public Transform[] rightSpawnPoints;
    public Transform bossSpawnPoint; // assign titik spawn boss di Inspector

    [Header("Spawn Settings")]
    public int baseMaxZombiesPerWave = 300;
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

    // --- State baru untuk boss ---
    private bool bossSpawned = false;
    private bool bossAlive = false;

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

        bool semuaKrocoSudahDiSpawn = zombiesSpawnedThisWave >= maxZombiesThisWave;
        bool semuaKrocoSudahMati = zombiesKilledThisWave >= maxZombiesThisWave;

        // Spawn boss kalau semua kroco sudah habis & boss belum di-spawn
        if (semuaKrocoSudahDiSpawn && semuaKrocoSudahMati && !bossSpawned)
        {
            SpawnBoss();
        }

        // Wave lanjut kalau boss sudah mati (ditangani OnBossDied)
        // Letter check tetap berlaku
        if (semuaKrocoSudahDiSpawn && semuaKrocoSudahMati && bossSpawned && !bossAlive
            && WordPuzzleManager.Instance.IsCurrentLetterCollected())
        {
            NextWave();
        }

        // Spawn kroco selama kuota belum habis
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
        maxZombiesThisWave = baseMaxZombiesPerWave + (wave * 10);

        // Reset state boss tiap wave baru
        bossSpawned = false;
        bossAlive = false;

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
            isGameOver = true;
            waveUI.ShowWinScreen();
        }
    }

    void SpawnBoss()
    {
        if (bossPrefab == null)
        {
            Debug.LogWarning("Boss prefab belum di-assign!");
            return;
        }

        Transform spawnPoint = bossSpawnPoint != null ? bossSpawnPoint : GetSpawnPoint();
        if (spawnPoint == null) return;

        GameObject bossObj = Instantiate(bossPrefab, spawnPoint.position, Quaternion.identity);
        bossSpawned = true;
        bossAlive = true;

        // Kasih tau si boss siapa spawner-nya
        ZombieAI bossScript = bossObj.GetComponent<ZombieAI>();
        if (bossScript != null)
        {
            bossScript.spawner = this;
        }

        Debug.Log($"Boss wave {currentWave} spawned!");
    }

    // Dipanggil oleh script BossEnemy saat boss mati
    public void OnBossDied()
    {
        bossAlive = false;
        Debug.Log($"Boss wave {currentWave} mati!");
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

        if (pool == null || pool.Length == 0) return null;

        return pool[Random.Range(0, pool.Length)];
    }

    GameObject ChooseZombieType()
    {
        float roll = Random.value;

        switch (currentWave)
        {
            case 1:
                return roll < 0.7f ? walkerPrefab : runnerPrefab;
            case 2:
                return roll < 0.5f ? walkerPrefab : runnerPrefab;
            case 3:
                if (roll < 0.40f) return walkerPrefab;
                else if (roll < 0.75f) return runnerPrefab;
                else return bloaterPrefab;
            case 4:
                if (roll < 0.35f) return walkerPrefab;
                else if (roll < 0.65f) return runnerPrefab;
                else return bloaterPrefab;
            case 5:
                if (roll < 0.25f) return walkerPrefab;
                else if (roll < 0.65f) return runnerPrefab;
                else return bloaterPrefab;
            case 6:
                if (roll < 0.20f) return walkerPrefab;
                else if (roll < 0.55f) return runnerPrefab;
                else return bloaterPrefab;
            default:
                return walkerPrefab;
        }
    }

    float GetSpawnInterval()
    {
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

        // Gizmo titik spawn boss
        if (bossSpawnPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(bossSpawnPoint.position, 1f);
        }
    }
}