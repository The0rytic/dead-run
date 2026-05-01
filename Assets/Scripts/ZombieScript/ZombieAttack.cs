using UnityEngine;
using System.Collections;

public class ZombieAttack : MonoBehaviour
{
    public float attackCooldown = 1f;
    public AudioClip attackSound;

    private Animator anim;
    private Transform player;
    private float attackTimer = 0f;

    private ZombieAI zombieAI;

    void Start()
    {
        anim = GetComponent<Animator>();
        zombieAI = GetComponent<ZombieAI>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (attackTimer > 0)
            attackTimer -= Time.deltaTime;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player") && attackTimer <= 0f)
        {
            zombieAI.isAttacking = true;

            Vector2 dir = (player.position - transform.position);
            zombieAI.PlayAttackAnimation(dir);
            AudioSource aus = GetComponent<AudioSource>();
            if (aus != null && attackSound != null)
                aus.PlayOneShot(attackSound);

            PlayerHealth ph = other.GetComponent<PlayerHealth>();
            if (ph != null)
                ph.TakeDamage(zombieAI.damage);

            attackTimer = attackCooldown;

            StartCoroutine(StopAttack());
        }
    }

    IEnumerator StopAttack()
    {
        yield return new WaitForSeconds(0.35f);
        zombieAI.isAttacking = false;
    }
}
