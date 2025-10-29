using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem.XInput;

public class Entity : MonoBehaviour
{
    
    protected Animator animate; //Controls Animationms
    protected Rigidbody2D rb;   //Controls physics and movement
    protected Collider2D col;   //collision and hit ditection
    protected SpriteRenderer sr;//visuals of hit feedback

    [Header("Health")]
    [SerializeField] private int maxHealth = 1; //max hp for entity
    [SerializeField] private int currentHealth; //current hp
    [SerializeField] private Material damageMaterial;//material swap when hit
    [SerializeField] private float damageFlashDuration = 0.1f;// material swap when hit duration
    private Coroutine damageFeedbackCoroutine; // So we can restart the flash if hit multiple times fast              

    [Header("Attack Details Basic")]
    [SerializeField] protected float attackRadius;      //attack radius of melee
    [SerializeField] protected Transform attackPoint;   //Position of melee hitbox



    [Header("Attack Details Dash")]
    [SerializeField] protected float dashAttackRadius;  //Dash attack radius
    [SerializeField] protected Transform dashAttackPoint;//position of dash hitbox


    [Header("Collision Details")]
    [SerializeField] private float groundCheckDistance; //raycast downward to check if grounded
    [SerializeField] private LayerMask whatIsGround;    //determins what counts as ground layer


    [SerializeField] protected LayerMask whatIsTarget; //which layer this entity is allowed to damage
     
    //Direction and jump logic
    protected int facingDir = 1;
    protected bool facingRight = true;
    protected bool isGrounded;
    protected bool canMove = true;

    protected virtual void Awake() // Grab core components when the object is created.
    {
     
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        animate = GetComponentInChildren<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();

        currentHealth = maxHealth;
    }

    public virtual void EnableJumpAndMovement(bool enable) //called to enable/disable movement+ Jumping for this entity
    {
        canMove = enable;
    }

    protected virtual void Update()
    {
        HandleCollisions(); //grounded check
        MovementControl();  //apply movement
        HandleAnimations(); //pushes physics into animator
        invertCharacter();  //flips sprite depending on movement direction

        if(Input.GetButtonDown("Pause"))
        {
            
        }
    }

  public void DamageTarget()        //called by animation durring normal attack animation checks if theres a target in attack radius and deals damage
{
    Collider2D[] enemyColliders = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, whatIsTarget);

    foreach (Collider2D enemy in enemyColliders)
    {
        Entity entityTarget = enemy.GetComponent<Entity>();
        if (entityTarget != null)
        {
            entityTarget.TakeDamage();
        }
    }
}

public void DamageDashTarget()   //called by animation durring dash attack animation checks if theres a target in attack radius and deals damage
{
    Collider2D[] enemyColliders = Physics2D.OverlapCircleAll(dashAttackPoint.position, dashAttackRadius, whatIsTarget);

    foreach (Collider2D enemy in enemyColliders)
    {
        Entity entityTarget = enemy.GetComponent<Entity>();
        if (entityTarget != null)
        {
            entityTarget.TakeDamage();
        }
    }
}


    public void TakeDamage()        //called when entity is damaged to show visual flash audioand minuses hp
    {
        currentHealth = currentHealth - 1;


        PlayDamageFeedback();
        PlayDamageSound();


        if (currentHealth <= 0)
        {
            Die();
        }
    }
    protected virtual void PlayDamageSound() //sound hook for entity damage
{
    AudioManager.instance.PlayEnemyDamage();
}


    private void PlayDamageFeedback()   //handles flashing feedback when hit
    {
        // If already flashing from a previous hit, restart it
        if (damageFeedbackCoroutine != null)
        {
            StopCoroutine(damageFeedbackCoroutine);
        }
        StartCoroutine(DamageFeedbackCo());
    }

    private IEnumerator DamageFeedbackCo()    // Actually swaps the material to "hurt" material for a moment, then puts it back
    {
        Material originalMat = sr.material;
        sr.material = damageMaterial;
        yield return new WaitForSeconds(damageFlashDuration);
        sr.material = originalMat;
    }

    protected virtual void Die() //when hp hits 0 stops animation disables collider launches body to simulate death pop and destroys object after 3 seconds
    {
        animate.enabled = false;
        col.enabled = false;
        rb.gravityScale = 12;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 15);
        Destroy(gameObject, 3);
    }

    protected void HandleAnimations() // Push physics values into animator
    {
        animate.SetFloat("XVelocity", rb.linearVelocity.x);
        animate.SetBool("isGrounded", isGrounded);
        animate.SetFloat("YVelocity", rb.linearVelocity.y);

    }

    protected virtual void HandleAttack() //triggers the attack animation if grounded
    {
        if(isGrounded)
        {
            animate.SetTrigger("attack");
            
        }
    }

    protected virtual void MovementControl()
    {
    
    }

    protected virtual void HandleCollisions() //handles collisions
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatIsGround); //ground check with raycast
    }
    
    protected virtual void invertCharacter() //automatic flipping logic
    {
        if (rb.linearVelocity.x > 0 && !facingRight)
        {
            flip();
        }
        else if (rb.linearVelocity.x < 0 && facingRight)
        {
            flip();
        }
    }

    public void flip()  //flips sprite by scaling x by -1
    {
        facingRight = !facingRight;
        facingDir = facingDir * -1;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void OnDrawGizmos() //gizmo for scene view
    {
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -groundCheckDistance, 0));
        if (attackPoint != null)
        {
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
        if (dashAttackPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(dashAttackPoint.position, dashAttackRadius);
        }
    }
}
