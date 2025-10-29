using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem.XInput;

public class Player : Entity
{
    
    [Header("Movement Details")]
    [SerializeField] protected float movementSpeed = 3.5f; //Players Movespeed
    [SerializeField] private float JumpPower = 8;          //Jump Height

    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 18f;        //Dash Speed
    [SerializeField] private float dashDuration = 0.25f;   //Dash Length
    [SerializeField] private float dashCooldown = 0.5f;    //Dash Cooldown

    [Header("Kunai Settings")]
    [SerializeField] private GameObject kunaiPrefab;       //Kunai Prefab
    [SerializeField] private Transform kunaiSpawnPoint;    //Kunai Spawnpoint
    [SerializeField] private float kunaiCooldown = 0.4f;   //Kunai Cooldown
    [SerializeField] private int kunaiDamage = 1;          //Damage of Kunai

private bool canThrowKunai = true;                         //Bool to Check if Kunai can be thrown
private bool isDashing = false;                            //Bool to check if dash is currently active
private bool canDash = true;                               //Bool to check if you can dash
private bool canJump = true;                               //Bool to check if you can jump
private float xInput;                                      //Input for left right


    protected override void Update()                       //Runs Update from Entity and reads player input
    {
        base.Update();
        InputControl();
    }

    private void InputControl()                            //Input Controls and plays audio for attack kunai and dash
{
    xInput = Input.GetAxisRaw("Horizontal");

    if (Input.GetKeyDown(KeyCode.Space))
    {
        TryToJump();
    }

    if (Input.GetKeyDown(KeyCode.Mouse0))
    {
         HandleAttack();
         AudioManager.instance.PlayAttack();
    }

    if (Input.GetKeyDown(KeyCode.E))
    {
        if (isGrounded && canDash)
        {
            StartCoroutine(Dash());
            AudioManager.instance.PlayDashAttack();
        }
    }

    if (Input.GetKeyDown(KeyCode.Q))
    {
        TryToThrowKunai();
    }
}

    private IEnumerator Dash()
    {
        canDash = false;                                   //Locks Dash till after cd is over
        isDashing = true;                                  //Overwrites movement stop for dash velocity

        animate.SetTrigger("Dash");                        //Plays Dash animation

        rb.linearVelocity = new Vector2(facingDir * dashSpeed, rb.linearVelocity.y); //Dashes the player


        yield return new WaitForSeconds(dashDuration);     //Dash duration

        isDashing = false;                                 //Normalizes speed

        yield return new WaitForSeconds(dashCooldown);     //Cooldown time after dash ends
        canDash = true;
    }

    protected override void PlayDamageSound()              //Plays sound when player takes damage
    {
    AudioManager.instance.PlayPlayerDamage();
    }


    protected override void MovementControl()              //Pauses movement while in attacking animations and allows you to when not attacking 
    {
        if (isDashing)
            return;

        if (canMove)
        {
            rb.linearVelocity = new Vector2(xInput * movementSpeed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    private void TryToJump()                               //Allows you to jump if grounded and not animation locked
    {
        if (isGrounded && canJump)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, JumpPower);
        }

    }

    public override void EnableJumpAndMovement(bool enable) //Freezes and unfreezes the players abilitiy to jump
    {
        base.EnableJumpAndMovement(enable);
        canJump = enable;

    }

    private void TryToThrowKunai()                         //checks cooldown for kunai spawns and fires the kunai and starts cooldown timer
{
        if (!canThrowKunai)
        {
            return;
        }

     SpawnKunai();

    StartCoroutine(KunaiCooldownCo());
}

public void SpawnKunai()                                   //Checks if kunai is wired in inspector creates kunai and assigns it the kunai script and checks for direction 
{                                                          //Checks what direction and what to damage and plays the kunai sound
    if (kunaiPrefab == null || kunaiSpawnPoint == null)
        return;

    GameObject newKunai = Instantiate(kunaiPrefab, kunaiSpawnPoint.position, Quaternion.identity);

    Kunai kunaiProj = newKunai.GetComponent<Kunai>();
        if (kunaiProj != null)
        {
            Vector2 throwDir = new Vector2(facingDir, 0f);
            kunaiProj.Initialize(throwDir, kunaiDamage, whatIsTarget);
        }
        AudioManager.instance.PlayKunai();

}

private IEnumerator KunaiCooldownCo()                      //locks and unlock Kunai ability while on cooldown
{
    canThrowKunai = false;
    yield return new WaitForSeconds(kunaiCooldown);
    canThrowKunai = true;
}

    protected override void Die()                         // function to call to kill player and end game
    {
        base.Die();
        UI.instance.ShowGameOverUI();
    }
    
}
