using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    [Header("Dash")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;

    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 movement;
    private Vector2 lastDir;

    private bool isDashing = false;
    private float dashTimer = 0f;
    private float dashCooldownTimer = 0f;
    private Vector2 dashDir;

    private PlayerStats stats;
    public float autoSaveInterval = 30f; // auto-save tiap 30 detik
    private float autoSaveTimer = 0f;

    void Start()
    {
        // Inisialisasi dulu sebelum LoadGame
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        lastDir = Vector2.down;
        stats = GetComponent<PlayerStats>();
        if (stats != null) moveSpeed = stats.moveSpeed;

        // Baru load save
        if (SceneLoader.shouldLoadSave)
        {
            LoadGame();
            SceneLoader.shouldLoadSave = false;
        }
    }

    void Update()
    {
        autoSaveTimer += Time.deltaTime;
        if (autoSaveTimer >= autoSaveInterval)
        {
            SaveGame();
            autoSaveTimer = 0f;
        }

        if (stats != null) moveSpeed = stats.moveSpeed;
        
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if (movement != Vector2.zero)
            lastDir = movement.normalized;

        // Hitung cooldown
        if (dashCooldownTimer > 0)
            dashCooldownTimer -= Time.deltaTime;

        // Hitung durasi dash
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0)
                isDashing = false;
        }

        // Trigger dash
        if (Input.GetKeyDown(KeyCode.Space) && !isDashing && dashCooldownTimer <= 0)
        {
            isDashing = true;
            dashTimer = dashDuration;
            dashCooldownTimer = dashCooldown;
            dashDir = movement != Vector2.zero ? movement.normalized : lastDir;
        }

        UpdateAnimation();
    }

    void FixedUpdate()
    {
        if (isDashing)
            rb.MovePosition(rb.position + dashDir * dashSpeed * Time.fixedDeltaTime);
        else
            rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);
    }

    void UpdateAnimation()
    {
        // Kalau bergerak
        if (movement != Vector2.zero)
        {
            // Gerak kiri/kanan → update lastDir
            if (movement.x > 0)
            {
                anim.Play("larikanan");
                lastDir = Vector2.right;
            }
            else if (movement.x < 0)
            {
                anim.Play("larikiri");
                lastDir = Vector2.left;
            }
            else if (movement.y < 0)
            {
                anim.Play("laridepan");
                lastDir = Vector2.down;
            }
            else if (movement.y > 0)
            {
                // Gerak ke atas → gunakan arah terakhir kiri/kanan
                if (lastDir.x > 0)
                    anim.Play("larikanan");
                else if (lastDir.x < 0)
                    anim.Play("larikiri");
                else
                    anim.Play("laridepan"); // fallback
            }
        }
        else
        {
            // Idle
            if (lastDir.x > 0)       anim.Play("idlekanan");
            else if (lastDir.x < 0)  anim.Play("idlekiri");
            else if (lastDir.y < 0)  anim.Play("idledepan");
            else                     anim.Play("idledepan");
        }
    }

    public void SaveGame()
    {
        SaveData data = new SaveData();

        // Position & health
        data.playerHealth = GetComponent<PlayerHealth>().currentHealth;
        data.playerX = transform.position.x;
        data.playerY = transform.position.y;

        // Ammo
        WeaponManager wm = FindObjectOfType<WeaponManager>();
        if (wm != null)
        {
            WeaponBase main      = wm.mainWeapon.GetComponent<WeaponBase>();
            WeaponBase secondary = wm.secondaryWeapon.GetComponent<WeaponBase>();
            WeaponBase shotgun   = wm.shotgunWeapon.GetComponent<WeaponBase>();

            data.ammoMain      = main.currentAmmo;
            data.ammoSecondary = secondary.currentAmmo;
            data.ammoShotgun   = shotgun.currentAmmo;

            data.magazineMain      = main.magazineSize;
            data.magazineSecondary = secondary.magazineSize;
            data.magazineShotgun   = shotgun.magazineSize;

            data.currentWeaponIndex = wm.GetCurrentIndex();
        }

        // PlayerStats
        PlayerStats stats = GetComponent<PlayerStats>();
        data.currentLevel = stats.currentLevel;
        data.currentXP = stats.currentXP;
        data.xpToNextLevel = stats.xpToNextLevel;
        data.damage = stats.damage;
        data.fireRate = stats.fireRate;
        data.moveSpeed = stats.moveSpeed;
        data.maxHealth = stats.maxHealth;
        data.pierce = stats.pierce;

        // Wave & score
        ZombieSpawner spawner = FindObjectOfType<ZombieSpawner>();
        data.score = spawner.score;
        data.wave = spawner.currentWave;


        ZombieAI[] allZombies = FindObjectsByType<ZombieAI>(FindObjectsSortMode.None);
        data.zombies = new ZombieData[allZombies.Length];
        for (int i = 0; i < allZombies.Length; i++)
        {
            ZombieData zd = new ZombieData();
            zd.x = allZombies[i].transform.position.x;
            zd.y = allZombies[i].transform.position.y;
            zd.health = allZombies[i].GetComponent<ZombieHealth>().currentHealth;
            zd.zombieType = allZombies[i].zombieType.ToString();
            data.zombies[i] = zd;
        }

        SaveSystem.Save(data);
    }

    public void LoadGame()
    {
        SaveData data = SaveSystem.Load();

        // Position & health
        GetComponent<PlayerHealth>().currentHealth = data.playerHealth;
        transform.position = new Vector3(data.playerX, data.playerY, -0.2f);

        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        GetComponent<Animator>().Rebind();
        GetComponent<Animator>().Update(0f);

        // Ammo
        WeaponManager wm = FindObjectOfType<WeaponManager>();
        if (wm != null)
        {
            WeaponBase main      = wm.mainWeapon.GetComponent<WeaponBase>();
            WeaponBase secondary = wm.secondaryWeapon.GetComponent<WeaponBase>();
            WeaponBase shotgun   = wm.shotgunWeapon.GetComponent<WeaponBase>();

            main.magazineSize      = data.magazineMain;
            main.currentAmmo       = data.ammoMain;

            secondary.magazineSize = data.magazineSecondary;
            secondary.currentAmmo  = data.ammoSecondary;

            shotgun.magazineSize   = data.magazineShotgun;
            shotgun.currentAmmo    = data.ammoShotgun;

            wm.EquipWeapon(data.currentWeaponIndex);
        }

        // PlayerStats
        PlayerStats stats = GetComponent<PlayerStats>();
        stats.currentLevel = data.currentLevel;
        stats.currentXP = data.currentXP;
        stats.xpToNextLevel = data.xpToNextLevel;
        stats.damage = data.damage;
        stats.fireRate = data.fireRate;
        stats.moveSpeed = data.moveSpeed;
        stats.maxHealth = data.maxHealth;
        stats.pierce = data.pierce;

       // Wave & score
        ZombieSpawner spawner = FindObjectOfType<ZombieSpawner>();
        spawner.score = data.score;
        spawner.StartWave(data.wave); // ganti dari spawner.currentWave = data.wave

        // LoadGame - tambah ini setelah baris load lainnya
        if (data.zombies != null)
        {
            // Hapus semua zombie yang ada di scene dulu
            ZombieAI[] existingZombies = FindObjectsByType<ZombieAI>(FindObjectsSortMode.None);
            foreach (ZombieAI z in existingZombies)
                Destroy(z.gameObject);

            // Spawn ulang zombie dari data
            foreach (ZombieData zd in data.zombies)
            {
                GameObject prefab = null;
                if (zd.zombieType == "Walker")       prefab = spawner.walkerPrefab;
                else if (zd.zombieType == "Runner")  prefab = spawner.runnerPrefab;
                else if (zd.zombieType == "Bloater") prefab = spawner.bloaterPrefab;

                if (prefab == null) continue;

                GameObject zombie = Instantiate(prefab, new Vector2(zd.x, zd.y), Quaternion.identity);
                zombie.GetComponent<ZombieHealth>().currentHealth = zd.health;
            }
        }
    }
}