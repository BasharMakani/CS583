using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    private Entity entity;

    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
    }

    public void DamageTarget()                      //when an attack point hits a target administers damage
    {
        entity.DamageTarget();
    }
    private void DisableJumpAndMovement()           //Locks player at begining of animation
    {
        entity.EnableJumpAndMovement(false);
    }

    private void EnableJumpAndMovement()            //unlocks player at begining of animation
    {
        entity.EnableJumpAndMovement(true);
    }
    
    public void DamageDashTarget()                  //when an attack point of dash hits a target administers damage
    {
        entity.DamageDashTarget();
    }
 
    public void SpawnKunai()                        // Spawns a kunai from the Player script when the throw motion happens.
    {
    GetComponentInParent<Player>().SpawnKunai();
    }


}
