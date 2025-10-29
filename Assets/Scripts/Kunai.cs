using UnityEngine;

public class Kunai : MonoBehaviour
{
    [SerializeField] private float speed = 12f;                        //Travel speed of Kunai
    [SerializeField] private int damage = 1;                           //Damage of Kunai
    [SerializeField] private float lifetime = 2f;                      //Seconds before kunai disapears
    [SerializeField] private LayerMask whatIsTarget;                   //Determins what the Kunai can hit

    private Vector2 direction;                                         //Determins direction Kunai will go
    private Rigidbody2D rb;                                            //Rigid body for physics

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Vector2 dir, int damageAmount, LayerMask targetMask)   //Called when kunai is spawned by the player determins damage direction and collision targets
    {
        direction = dir.normalized;                                               //movement assurance
        damage = damageAmount;
        whatIsTarget = targetMask;

        if (direction.x < 0f)                                                     //flips sprite depending on direction
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1f;
            transform.localScale = scale;
        }

        rb.linearVelocity = direction * speed;                                      //Initial Velocity

        Destroy(gameObject, lifetime);                                              //Destroys kunais after set time to ensure missed kunais dont float in the abyss
    }

    private void OnTriggerEnter2D(Collider2D collision)            //Detects collision
    {
        TryHit(collision);
    }

    private void OnCollisionEnter2D(Collision2D collision)         //Detects collision
    {
        TryHit(collision.collider);
    }

    private void TryHit(Collider2D col)                             //Checks if object being hit is valid target and applies damage 
    {
        if (((1 << col.gameObject.layer) & whatIsTarget.value) == 0)
            return;

        Entity enemy = col.GetComponent<Entity>();
        if (enemy != null)
        {
            enemy.TakeDamage();
        }

        Destroy(gameObject);                                        //Destroys Kunai
    }
}
