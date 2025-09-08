using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;

    [SerializeField] private GameObject clickIndicatorPrefab;
    [SerializeField] private float speedDampTime = 0.05f;
    [SerializeField] private float rotationSpeed = 15f;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private MenuManager menuManager;

    private GameObject currentIndicator;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        agent.updateRotation = false;
        agent.updateUpAxis = true;
    }

    void Update()
    {
        HandleMouseClick();
        MoveAndRotate();
        UpdateAnimation();
        CheckIndicatorReached();
    }

    private void HandleMouseClick()
    {
        if (Input.GetMouseButtonDown(1))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundMask))
            {
                agent.SetDestination(hit.point);
                if (currentIndicator != null) Destroy(currentIndicator);
                if (clickIndicatorPrefab != null)
                {
                    currentIndicator = Instantiate(
                        clickIndicatorPrefab,
                        hit.point + Vector3.up * 0.2f,
                        Quaternion.identity
                    );
                }
            }
        }
    }

    private void MoveAndRotate()
    {
        Vector3 velocity = agent.velocity;
        velocity.y = 0;
        if (velocity.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(velocity);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    private void UpdateAnimation()
    {
        float speedPercent = agent.velocity.magnitude / agent.speed;
        if (speedPercent < 0.05f) speedPercent = 0f;
        animator.SetFloat("Speed", speedPercent, speedDampTime, Time.deltaTime);
    }

    public void TriggerHitAnimation(Transform enemy)
    {
        StartCoroutine(PlayHitDeath(enemy));
    }

    private IEnumerator PlayHitDeath(Transform enemy)
    {
        FaceTowards(enemy.position);
        //float originalOffset = agent.baseOffset;
        yield return new WaitForSeconds(0.9f);
        //agent.baseOffset = originalOffset - 0.35f;
        animator.SetTrigger("IsHit");
        yield return new WaitForSeconds(1.5f);
        if (menuManager != null) menuManager.ShowLoseMenu();
    }

    public void FaceTowards(Vector3 target)
    {
        Vector3 dir = (target - transform.position).normalized;
        dir.y = 0;
        if (dir.magnitude > 0)
        {
            Quaternion rot = Quaternion.LookRotation(dir);
            transform.rotation = rot;
        }
    }

    private void CheckIndicatorReached()
    {
        if (currentIndicator != null)
        {
            float distance = Vector3.Distance(transform.position, currentIndicator.transform.position);
            if (distance < 0.5f)
            {
                agent.ResetPath();
                Destroy(currentIndicator);
            }
        }
    }

    public void Win()
    {
        if (menuManager != null) menuManager.ShowWinMenu();
    }
}
