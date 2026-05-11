using UnityEngine;

public class ZombieAI : MonoBehaviour
{
    public enum ZombieType { Walker, Runner, Bloater }
    public ZombieType zombieType;

    [Header("Stats")]
    public bool isBoss = false;
    public float speed = 1.5f;
    public int damage = 10;

    [Header("AI State")]
    public bool isAttacking = false;
    public bool isDead = false;

    [Header("Obstacle Avoidance")]
    public float rayLength = 0.7f;
    public float separationRadius = 0.5f;
    public float separationForce = 0.6f;

    private Animator anim;
    private Transform player;
    private Rigidbody2D rb;
    private string prefix;

    private static int zombieLayerMask;

    private Vector2 velocity;
    private Vector2 lastPos;
    private float stuckTimer;

    private Vector2 forcedDir;
    private float forcedTimer;
    private int stuckCounter = 0;

    private float pathUpdateTimer = 0f;
    private Vector2 cachedDir = Vector2.zero;

    public ZombieSpawner spawner;
    private PlayerStats playerStats;

    private string currentAnim = "";
    private string currentAttackAnim = "";

    [Header("Drop Settings")]
    public GameObject bloodDropPrefab;

    [Range(0f, 1f)]
    public float dropChance = 0.3f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip walkSound;
    public AudioClip deathSound;

    static readonly Collider2D[] separationBuffer = new Collider2D[12];
    ContactFilter2D separationFilter;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        zombieLayerMask = LayerMask.GetMask("Zombie");

        separationFilter = new ContactFilter2D();
        separationFilter.useLayerMask = true;
        separationFilter.layerMask = zombieLayerMask;
        separationFilter.useTriggers = false;

        spawner = FindFirstObjectByType<ZombieSpawner>();
        playerStats = FindAnyObjectByType<PlayerStats>();

        switch (zombieType)
        {
            case ZombieType.Walker:
                prefix = "zombiekecil";
                speed = 5f;
                damage = 5;
                break;

            case ZombieType.Runner:
                prefix = "zombieaxe";
                speed = 6f;
                damage = 3;
                break;

            case ZombieType.Bloater:
                prefix = "zombiebesar";
                speed = 10f;
                damage = 90;
                break;
        }

        lastPos = rb.position;

        cachedDir = ((Vector2)player.position - rb.position).normalized;
        forcedDir = cachedDir;
        forcedTimer = 0.5f;
    }

    void Update()
    {
        if (isDead || isAttacking || player == null) return;
        DetectStuck();
    }

    void FixedUpdate()
    {
        if (isDead || isAttacking || player == null) return;

        Vector2 toPlayer = ((Vector2)player.position - rb.position).normalized;

        Vector2 dir;

        if (forcedTimer > 0f)
        {
            forcedTimer -= Time.fixedDeltaTime;
            dir = forcedDir;
        }
        else
        {
            pathUpdateTimer -= Time.fixedDeltaTime;
            if (pathUpdateTimer <= 0f)
            {
                cachedDir = GetBestDirection(toPlayer);
                pathUpdateTimer = 0.15f;
            }
            dir = cachedDir;
        }

        Vector2 separation = GetSeparationForce();

        Vector2 desired = (dir + separation * 0.7f).normalized * speed;

        velocity = Vector2.Lerp(velocity, desired, Time.fixedDeltaTime * 10f);

        rb.linearVelocity = velocity;

        if (velocity.sqrMagnitude > 0.01f)
        {
            PlayMoveAnimation(velocity);

            if (audioSource != null && walkSound != null && !audioSource.isPlaying)
            {
                audioSource.clip = walkSound;
                audioSource.loop = true;
                audioSource.Play();
            }
        }
        else
        {
            if (audioSource != null && audioSource.isPlaying)
                audioSource.Stop();
        }
    }

    Vector2 GetBestDirection(Vector2 toPlayer)
    {
        if (!IsBlocked(toPlayer)) return toPlayer;

        Vector2 left45 = Rotate(toPlayer, 45f);
        if (!IsBlocked(left45)) return left45;

        Vector2 right45 = Rotate(toPlayer, -45f);
        if (!IsBlocked(right45)) return right45;

        Vector2 left90 = Rotate(toPlayer, 90f);
        if (!IsBlocked(left90)) return left90;

        Vector2 right90 = Rotate(toPlayer, -90f);
        if (!IsBlocked(right90)) return right90;

        return toPlayer;
    }

    void DetectStuck()
    {
        stuckTimer += Time.deltaTime;

        if (stuckTimer < 0.35f) return;

        stuckTimer = 0f;

        float moved = Vector2.Distance(rb.position, lastPos);

        if (moved < 0.04f && forcedTimer <= 0f)
        {
            stuckCounter++;

            if (stuckCounter >= 10)
            {
                Vector2 randomOffset = Random.insideUnitCircle.normalized * Random.Range(3f, 5f);
                rb.position = (Vector2)player.position + randomOffset;
                stuckCounter = 0;
                lastPos = rb.position;
                return;
            }

            Vector2 toPlayer = ((Vector2)player.position - rb.position).normalized;

            Vector2 left = Rotate(toPlayer, 90f);
            Vector2 right = Rotate(toPlayer, -90f);

            if (!IsBlocked(left))
                forcedDir = left;
            else if (!IsBlocked(right))
                forcedDir = right;
            else
                forcedDir = Random.insideUnitCircle.normalized;

            forcedTimer = Random.Range(0.3f, 0.6f);
        }
        else
        {
            stuckCounter = 0;
        }

        lastPos = rb.position;
    }

    bool IsBlocked(Vector2 dir)
    {
        RaycastHit2D hit = Physics2D.Raycast(rb.position, dir, rayLength);

        if (!hit.collider) return false;
        if (hit.collider.attachedRigidbody == rb) return false;
        if (hit.collider.isTrigger) return false;
        if (hit.collider.CompareTag("Player")) return false;

        return true;
    }

    Vector2 GetSeparationForce()
    {
        int count = Physics2D.OverlapCircle(
            rb.position,
            separationRadius,
            separationFilter,
            separationBuffer
        );

        Vector2 force = Vector2.zero;
        int valid = 0;

        for (int i = 0; i < count; i++)
        {
            Collider2D c = separationBuffer[i];
            if (!c) continue;
            if (c.attachedRigidbody == rb) continue;

            Vector2 diff = rb.position - (Vector2)c.transform.position;
            float dist = diff.magnitude;
            if (dist < 0.001f) continue;

            force += diff / dist;
            valid++;

            if (valid >= 5) break;
        }

        if (valid > 0)
        {
            force /= valid;
            force = force.normalized * separationForce;
        }

        return force;
    }

    Vector2 Rotate(Vector2 v, float deg)
    {
        float r = deg * Mathf.Deg2Rad;
        float cos = Mathf.Cos(r);
        float sin = Mathf.Sin(r);

        return new Vector2(
            v.x * cos - v.y * sin,
            v.x * sin + v.y * cos
        );
    }

    void PlayMoveAnimation(Vector2 dir)
    {
        if (!anim) return;

        string animName = "lari" + GetArahWalk(dir) + prefix;

        if (animName == currentAnim) return;

        currentAnim = animName;
        anim.Play(animName);
    }

    public void PlayAttackAnimation(Vector2 dir)
    {
        if (!anim) return;

        string animName = "attack" + prefix + GetArahAction(dir);

        if (animName == currentAttackAnim) return;

        currentAttackAnim = animName;
        anim.Play(animName);
    }

    public void PlayDeathAnimation()
    {
        if (isDead) return;

        isDead = true;

        if (audioSource != null && deathSound != null)
        {
            audioSource.loop = false;
            audioSource.PlayOneShot(deathSound);
        }

        rb.linearVelocity = Vector2.zero;

        if (!player) return;

        Vector2 dir = (player.position - transform.position).normalized;
        anim.Play("mati" + prefix + GetArahAction(dir));

        if (spawner != null) spawner.OnZombieDied();
        if (spawner != null && isBoss) spawner.OnBossDied(); // tambah ini
        if (playerStats != null) playerStats.AddXP(20f);

        Destroy(gameObject, 1f);
    }

    string GetArahWalk(Vector2 dir)
    {
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
            return dir.x > 0 ? "kanan" : "kiri";
        else
            return dir.y > 0 ? "belakang" : "depan";
    }

    string GetArahAction(Vector2 dir)
    {
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
            return dir.x > 0 ? "kanan" : "kiri";
        else
            return dir.y > 0 ? "kanan" : "kiri";
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, transform.up * rayLength);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, separationRadius);
    }
}