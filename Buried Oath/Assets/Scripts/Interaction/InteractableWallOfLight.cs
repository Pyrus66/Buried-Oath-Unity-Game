using UnityEngine;

public class InteractableWallOfLight : Interactable
{
    GameObject enterPoint;
    [SerializeField] bool isEnterToBoss;
    public bool IsEnterToBoss
    {
        get
        {
            return isEnterToBoss;
        }
    }

    GameObject player;


    Collider playerCollider;
    Collider objectCollider;

    GameController gameControllerScript;
    EnemySpawner enemySpawner;

    public override void Start()
    {
        base.Start();
        gameControllerScript = GameController.Instance;
        enemySpawner = EnemySpawner.Instance;
        enterPoint = this.gameObject.transform.Find("EnterPoint").gameObject;

        player = GameObject.FindWithTag("Player");

        playerCollider = player.GetComponent<Collider>();
        objectCollider = this.GetComponent<Collider>();
    }

    public override void Interact(Character character = null)
    {
        base.Interact(character);
        if (character == null)
        {
            return;
        }
        isInteractable = false;

        //gameObject.layer = LayerMask.NameToLayer("Default");
        Physics.IgnoreCollision(playerCollider, objectCollider);
        character.entering.idWall = gameControllerScript.GetIDByGameObject(gameObject);
        character.movementSM.ChangeState(character.entering);
        character.transform.SetPositionAndRotation(enterPoint.transform.position, enterPoint.transform.rotation);

        if(IsEnterToBoss)
        {
            enemySpawner.SpawnBoss(gameControllerScript.GetIDByGameObject(gameObject));
        }


    }
    public void ResetWall()
    {
        isInteractable = true;
        gameObject.layer = LayerMask.NameToLayer("Interactable");
    }
    public void BossDefeated()
    {
        gameObject.SetActive(false);
    }
}
