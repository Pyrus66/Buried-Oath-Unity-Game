using NUnit.Framework;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : Mob
{
    [SerializeField] string currentState;

    public StateMachineAi movementSM;
    public StandingStateAi standing;
    public AttackStateAi attacking;
    public GetDamageStateAi gettingDamage;
    public DyingStateAi dying;
    public ScreamingStateAi screaming;

    public Transform CameraTarget;

    [Header("Combat")]
    [SerializeField] float attackCD = 3f;
    public float AttackCD
    {
        get
        {
            return attackCD;
        }
        set
        {
            attackCD = value;
        }
    }
    [SerializeField] float attackRange = 1f;
    public float AttackRange
    {
        get
        {
            return attackRange;
        }
        set
        {
            attackRange = value;
        }
    }
    [SerializeField] float aggroRange = 4f;
    public float AggroRange
    {
        get
        {
            return aggroRange;
        }
        set
        {
            aggroRange = value;
        }
    }

    public GameObject target;
    public NavMeshAgent agent;
    [HideInInspector] public EnemyStats enemyStats; 
    public float timePassed;
    public float newDestinationCD = 0.5f;

    readonly float rotationSpeed = 2f;
    [SerializeField]  bool aggroOnTarget = false;
    public bool AggroOnTarget
    {
        get
        {
            return aggroOnTarget;
        }
        set
        {
            aggroOnTarget = value;
        }
    }
    public float viewAngle = 80f; 
    public LayerMask obstacleMask;

    private float aggroPersistTime = 1f;
    public float lastTimeSawTarget = -1f; 
    public float waitingTimeToReturn = 5f; 

    public Transform startLocalization;

    public PlayerStats targetPlayerStats;


    public Transform enemyEyes; 
    public float eyeHeight = 1.5f; 
    public float detectionThreshold = 0.25f; 
    public float detectionTimer = 0f;

    public List<AttackSO> attacks = new(); 

    public AttackSO selectedAttack;
    protected override void Start()
    {
        base.Start();

        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        enemyStats = GetComponent<EnemyStats>();
        equipment = GetComponent<Equipment>();
        equipment.enemy = this;
        equipment.enemyStats = enemyStats;

        target = GameObject.FindGameObjectWithTag("Player");
        if(target == null )
        {
            Debug.LogError("Not found player!");
        }
        if(!target.TryGetComponent<PlayerStats>(out PlayerStats ps))
        {
            Debug.LogError("Not found TargetStats!");
        }

        targetPlayerStats = ps;

        movementSM = new StateMachineAi();
        standing = new StandingStateAi(this, movementSM);
        attacking = new AttackStateAi(this, movementSM);
        gettingDamage = new GetDamageStateAi(this, movementSM);
        dying = new DyingStateAi(this, movementSM);
        screaming = new ScreamingStateAi(this, movementSM);

        obstacleMask = LayerMask.GetMask("Default", "Interactable", "Weapon");

        RandomNumber();

        if (gameControllerScript != null)
        {
            startLocalization = gameControllerScript.enemySpawner.GetLocalization(this.gameObject);
        }

        movementSM.Initialize(standing);
    }
    void Update()
    {
        animator.SetFloat("speed", agent.velocity.magnitude / agent.speed);

        movementSM.currentStateAi.HandleInput();
        movementSM.currentStateAi.LogicUpdate();
    }

    void FixedUpdate()
    {
        currentState = movementSM.currentStateAi.ToString();
        if (!targetPlayerStats.Alive)
        {
            AggroOnTarget = false;
            //target = null;
        }
        
        movementSM.currentStateAi.PhysicsUpdate();
        timePassed += Time.fixedDeltaTime;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, aggroRange);
    }
    public void RandomNumber()
    {
        AttackCD = Random.Range(2f, 4.5f);
    }
    public void SmoothLookAtTarget()
    {
        if (!targetPlayerStats.Alive) return;

        Vector3 direction = (target.transform.position - transform.position).normalized;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
    }
    public bool CanSeeTarget()
    {
        if (!targetPlayerStats.Alive || !enemyStats.Alive)
        {
            AggroOnTarget = false;
            return false;
        }

        if (Time.time - lastTimeSawTarget < aggroPersistTime)
        {
            AggroOnTarget = true; 
            return true;
        }

        Vector3 directionToTarget = (target.transform.position - transform.position).normalized;
        float distanceToTarget = Vector3.Distance(transform.position, target.transform.position);

        if (distanceToTarget > AggroRange)
        {
            AggroOnTarget = false;
            return false;
        }

        if (AggroOnTarget)
        {
            return true;
        }

        float angleToTarget = Vector3.Angle(transform.forward, directionToTarget);
        if (angleToTarget > viewAngle)
        {
            return false;
        }

        Vector3 rayStart = enemyEyes != null ? enemyEyes.position : transform.position + Vector3.up * eyeHeight;
        Debug.DrawRay(rayStart, directionToTarget * AggroRange, Color.red, 0.1f);

        bool visible = false;
        if (!Physics.Raycast(rayStart, directionToTarget, out RaycastHit hit, distanceToTarget, obstacleMask))
        {
            visible = true;
        }
        else
        {
            if (hit.collider.gameObject == target)
            {
                visible = true;
                Debug.Log("Raycast trafi³ w gracza!");
            }
        }

        if (distanceToTarget <= 4f)
        {
            visible = true;
        }

        if (visible)
        {
            

            lastTimeSawTarget = Time.time;
            AggroOnTarget = true;
                return true;
        }

        AggroOnTarget = false;
        return false;
    }
    public void ResetAllTriggers()
    {
        ResetAllTriggers(animator);
        enemyStats.AnimationValue = 0;
    }
    public override bool HasTriggerParameter(Animator animator, string triggerName)
    {
        return base.HasTriggerParameter(animator, triggerName);
    }
}
