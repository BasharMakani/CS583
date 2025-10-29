using UnityEngine;

public class Boss : Entity                                          
{
    private bool playerDetected;                //true when the player is within boss's attack range
    private EnemyRespawn spawner;               //Refrence to enemy spawner

    [Header("Movement Details")]
    [SerializeField] protected float movementSpeed = 2f;    //Movement speed

    [Header("Boss Attack Settings")]
    [SerializeField] private float attackCooldown = 1.5f;   //Attack CD
    private float attackTimer;

    protected override void Awake()                         //Gets refrence to enemy spawner in scene and notifys that the boss is dead
    {
        base.Awake();
        spawner = FindFirstObjectByType<EnemyRespawn>();
    }

    protected override void Update()                        // runs base class logic checks for attack availabiltiy
    {
        base.Update();

        HandleAttack();
    }

    protected override void HandleAttack()                  //checks if player is in frame and attack is off cd to attack
    {
        attackTimer -= Time.deltaTime;

        if (playerDetected && attackTimer <= 0f)
        {
            animate.SetTrigger("attack");               //plays attack animation
            attackTimer = attackCooldown;               //resets attack cd
        }
    }

    protected override void PlayDamageSound()          //plays damage sound for boss
    {
    AudioManager.instance.PlayBossDamage();
    }

    protected override void MovementControl()           //movement check for boss incase of animation lock
    {
        if (canMove == true)
        {
            rb.linearVelocity = new Vector2(facingDir * movementSpeed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    protected override void HandleCollisions()         //colision check
    {
        base.HandleCollisions();

        playerDetected = Physics2D.OverlapCircle(attackPoint.position, attackRadius, whatIsTarget);
    }

    protected override void Die()                      //boss death behavior and end game ui call
    {
        base.Die();

        if (spawner != null)
        {
            spawner.BossDefeated();
        }

        UI.instance.ShowVictoryUI();
    }
}
