using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;
public class Character : Mob
{
    [SerializeField] string currentState;

    [Header("Controls")]
    public float playerSpeed = 5.0f;
    public float crouchSpeed = 2.0f;
    public float sprintSpeed = 7.0f;
    public float jumpHeight = 0.8f;
    public float gravityMultiplier = 2;
    public float rotationSpeed = 5f;
    public float crouchColliderHeight = 1.35f;

    [Header("Animation Smoothing")]
    [Range(0, 1)]
    public float speedDampTime = 0.1f;
    [Range(0, 1)]
    public float velocityDampTime = 0.9f;
    [Range(0, 1)]
    public float rotationDampTime = 0.2f;
    [Range(0, 1)]
    public float airControl = 0.5f;
    public StateMachine movementSM;
    public StandingState standing;
    public SprintState sprinting;
    public AttackState attacking;
    public RollState rolling;
    public GetDamageState gettingDamage;
    public DyingState dying;
    public SittingDownState sittingDown;
    public StandingUpState standingUp;
    public EnteringState entering;
    public UsingItemState usingItem;

    [HideInInspector]
    public float gravityValue = -9.81f;
    [HideInInspector]
    public float normalColliderHeight;
    [HideInInspector]
    public Rigidbody rb;
    [HideInInspector]
    public PlayerInput playerInput;
    [HideInInspector]
    public Transform cameraTransform;
    [HideInInspector]
    public Vector3 playerVelocity;

    [HideInInspector]
    public PlayerStats playerStats;

    public GameObject LastBonfire;

    public float groundCheckDistance = 0.2f;
    public LayerMask groundLayer;

    public List<AttackSO> attacks = new();

    protected override void Start()
    {
        base.Start();

        rb = GetComponent<Rigidbody>();
        groundLayer = LayerMask.GetMask("Default");
        playerInput = GetComponent<PlayerInput>();
        playerStats = GetComponent<PlayerStats>();
        equipment.character = this;
        equipment.playerStats = playerStats;
        cameraTransform = Camera.main.transform;

        movementSM = new StateMachine();
        standing = new StandingState(this, movementSM);
        sprinting = new SprintState(this, movementSM);
        attacking = new AttackState(this, movementSM);
        rolling = new RollState(this, movementSM);
        gettingDamage = new GetDamageState(this, movementSM);
        dying = new DyingState(this, movementSM);
        sittingDown = new SittingDownState(this, movementSM);
        standingUp = new StandingUpState(this, movementSM);
        entering = new EnteringState(this, movementSM);
        usingItem = new UsingItemState(this, movementSM);

        movementSM.Initialize(standing);

        gravityValue *= gravityMultiplier;

    }
    private void Update()
    {
        movementSM.currentState.HandleInput();
        movementSM.currentState.LogicUpdate();
    }

    private void FixedUpdate()
    {
        currentState = movementSM.currentState.ToString();
        movementSM.currentState.PhysicsUpdate();
    }
    public void ResetAllTriggers()
    {
        ResetAllTriggers(animator);
        playerStats.AnimationValue = 0;
    }

    public bool IsGrounded()
    {
        float sphereRadius = 0.3f;

        bool isGrounded = Physics.SphereCast(transform.position + Vector3.up * 0.5f, sphereRadius, Vector3.down, out RaycastHit hit, groundCheckDistance);

        Debug.DrawRay(transform.position + Vector3.up * 0.5f, Vector3.down * groundCheckDistance, Color.blue);

        return isGrounded;
    }
}
