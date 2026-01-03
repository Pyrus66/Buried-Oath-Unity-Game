using UnityEngine;

public class InteractableBonfire : Interactable
{
    public override void Start()
    {
        base.Start();
    }

    public override void Interact(Character character = null)
    {
        base.Interact(character);

        if (character == null)
        {
            return;
        }
        character.LastBonfire = this.gameObject;
        Vector3 direction = (gameObject.transform.position - character.transform.position).normalized;
        direction.y = 0;
        character.transform.rotation = Quaternion.LookRotation(direction.normalized);
        character.movementSM.ChangeState(character.sittingDown);
    }
}
