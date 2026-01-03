using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using UnityEngine.UI;
using TMPro;

public class CameraLockOn : MonoBehaviour
{
    [SerializeField] Transform player;  
    [SerializeField] Transform viewPoint; 
    [SerializeField] GameObject cameraPlayer;  
    private CinemachineCamera cinemachineCamera;  
    private CinemachinePositionComposer cinemachinePositionComposer;
    private CinemachinePanTilt cinemachinePanTilt;

    private CinemachineInputAxisController cinemachineInputAxisController;
    LayerMask enemyLayer;
    LayerMask defaultLayer; 

    [SerializeField] float lockOnRange = 20f;
    [SerializeField] float minViewableAngle = -50f;  
    [SerializeField] float maxViewableAngle = 50f;  

    public Transform lockedTarget = null;  
    PlayerInput playerInput; 

    public float rotationSpeed = 50f;
    public float followDistance = 10f;

    PlayerStats playerStats;


    [SerializeField] GameObject statusBar;

    [SerializeField] Slider hpSlider;

    [SerializeField] TextMeshProUGUI hpText;

    [SerializeField] TextMeshProUGUI nameText;

    [SerializeField] GameObject cameraButton;

    private void Start()
    {
        if (TryGetComponent<PlayerInput>(out PlayerInput input))
        {
            playerInput = input;
        }
        if (TryGetComponent<PlayerStats>(out PlayerStats ps))
        {
            playerStats = ps;
        }

        enemyLayer = LayerMask.GetMask("Enemy");
        defaultLayer = LayerMask.GetMask("Default","Interactable");
        
        if(cameraPlayer.TryGetComponent<CinemachineCamera>(out CinemachineCamera cmc))
        {
            cinemachineCamera = cmc;
        }
        if (cameraPlayer.TryGetComponent<CinemachinePositionComposer>(out CinemachinePositionComposer cmpc))
        {
            cinemachinePositionComposer = cmpc;
        }
        if (cameraPlayer.TryGetComponent<CinemachineInputAxisController>(out CinemachineInputAxisController cmiac))
        {
            cinemachineInputAxisController = cmiac;
        }
        if (cameraPlayer.TryGetComponent<CinemachinePanTilt>(out CinemachinePanTilt cmpt))
        {
            cinemachinePanTilt = cmpt;
        }
    }

    private void Update()
    {
        if(playerInput == null)
        {
            return;
        }

        if (playerInput.actions["LockOn"].triggered)
        {
            if (lockedTarget == null)
            {
                FindTarget(); 
            }
            else
            {
                ClearTarget();  
            }
        }
        if (lockedTarget != null)
        {

            if(!playerStats.Alive || 
                (lockedTarget.TryGetComponent<EnemyStats>(out EnemyStats es) 
                && !es.Alive) || Vector3.Distance(this.gameObject.transform.position, lockedTarget.position)> lockOnRange)
            {
                ClearTarget();
                return;
            }
            UpdateCameraPosition(lockedTarget);

            if (lockedTarget.TryGetComponent(out CapsuleCollider capsCollider))
            {
                Vector3 offset = Vector3.up * (capsCollider.height * 1.5f);
                statusBar.transform.position = lockedTarget.transform.position + offset;

                statusBar.transform.rotation = Quaternion.LookRotation(statusBar.transform.position - Camera.main.transform.position);
            }

            hpSlider.maxValue = es.MaxHealthPoints;
            hpText.text = es.HealthPoints + "/" + es.MaxHealthPoints;
            hpSlider.value = es.HealthPoints;
            nameText.text = es.mobName;
        }
    }
    private void FindTarget()
    {
        Collider[] hits = Physics.OverlapSphere(player.position, lockOnRange, enemyLayer);
        Debug.Log("Enemies in range: " + hits.Length);
        if (hits.Length > 0)
        {
            float closestDistance = Mathf.Infinity;
            Transform closestTarget = null;
            foreach (Collider hit in hits)
            {
                Debug.Log("Found enemy: " + hit.name);
                Vector3 lockOnTargetDirection = hit.transform.position - player.position;
                float distance = Vector3.Distance(player.position, hit.transform.position); 
                float viewableAngle = Vector3.Angle(lockOnTargetDirection, cameraPlayer.transform.forward); 
                if (distance < closestDistance)
                {
                    if (!hit.TryGetComponent<EnemyStats>(out EnemyStats enemyStats))
                    {
                        continue;
                    }

                    if(!enemyStats.Alive)
                    {
                        continue;
                    }

                    if(viewableAngle > minViewableAngle && viewableAngle < maxViewableAngle)
                    {
                        if(Physics.Linecast(viewPoint.position, hit.transform.position, out RaycastHit hitLineCast, defaultLayer))
                        {
                            continue;
                        }
                        else
                        {
                            closestDistance = distance;
                            closestTarget = hit.transform;
                        }
                    }
                    
                }
            }

            if (closestTarget != null)
            {
                lockedTarget = closestTarget;
                cinemachineInputAxisController.enabled = false;
                Debug.Log("Locked on to: " + lockedTarget.name);
                statusBar.SetActive(true);
                cameraButton.SetActive(false);
            }
        }
        else
        {
            Debug.Log("No enemies found in range.");
        }
    }

    private void ClearTarget()
    {
        cinemachineInputAxisController.enabled = true;
        lockedTarget = null;
        statusBar.SetActive(false);
        cameraButton.SetActive(true);
        Debug.Log("Target cleared.");
    }
    private void UpdateCameraPosition(Transform target)
    {

        Vector3 directionToTarget = target.position - cinemachineCamera.transform.position;
        directionToTarget.y = 0; 

        Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);

        float targetPanAngle = targetRotation.eulerAngles.y;
        float targetTiltAngle = targetRotation.eulerAngles.x;

        if (targetPanAngle > 180f)
            targetPanAngle -= 360f; 

        cinemachinePanTilt.PanAxis.Value = Mathf.LerpAngle(cinemachinePanTilt.PanAxis.Value, targetPanAngle, rotationSpeed * Time.deltaTime);
        cinemachinePanTilt.TiltAxis.Value = Mathf.LerpAngle(cinemachinePanTilt.TiltAxis.Value, targetTiltAngle, rotationSpeed * Time.deltaTime);

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(player != null ? player.position : transform.position, lockOnRange);
    }
}
