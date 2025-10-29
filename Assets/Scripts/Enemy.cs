using UnityEngine;

public class Enemy : Entity
{

    private bool playerDetected;                                //bool to detect if player is in enemy attack range

    [Header("Movement Details")]
    [SerializeField] protected float movementSpeed = 3.5f;     //Movement speed

    protected override void Update()                           //Runs base logic plus if entity is in range to attack
    {
        base.Update();
        HandleAttack();
    }

    protected override void HandleAttack()                     //Logic to attack if entity is in range
    {
        if(playerDetected)
        {
            animate.SetTrigger("attack");
        }
    }

    protected override void MovementControl()                 //Basic movement and handles stops when the animation is locking movement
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
    protected override void HandleCollisions()              //detects if mob is on the ground and if in range of player
    {
        base.HandleCollisions();
        playerDetected = Physics2D.OverlapCircle(attackPoint.position, attackRadius, whatIsTarget);
    }

    protected override void Die()                          //base death behavior and increments kill count
    {
        base.Die();
        UI.instance.AddKillCount();
    }
}
