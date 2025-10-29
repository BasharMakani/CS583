using UnityEngine;

public class ObjectToProtect : Entity
{

    protected override void Awake() //calls entity for base componenets
    {
        base.Awake();
    }

    protected override void Update() // override to prevent stationary object flipping sprite direction
    {
        invertCharacter();

    }

    protected override void invertCharacter()   // override to prevent stationary object flipping sprite direction
    {

    }

    protected override void Die()           //death behavior and ends game when dead
    {
        base.Die();
        UI.instance.ShowGameOverUI();
    }
}
