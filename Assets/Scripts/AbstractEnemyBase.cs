using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public abstract class AbstractEnemyBase : MonoBehaviour
{
    public enum EnemyState { Default, Chase, Attack, Idle }

    protected NavMeshAgent agent;
    protected Transform player;
    protected Animator animator;

    protected EnemyState state;
    private Vector3 lastDestination;

    [SerializeField] protected float walkSpeed = 2f;
    [SerializeField] protected float runSpeed = 4f;
    [SerializeField] protected float attackRange = 1.2f;

    [SerializeField] private float viewDistance = 6f;
    [SerializeField] private float viewAngle = 37f;
    [SerializeField] private LayerMask obstructionMask;
    [SerializeField] private GameObject visionCone;

    protected virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        animator = GetComponentInChildren<Animator>();
        state = EnemyState.Default;
        OnEnterDefault();

        if (visionCone != null)
        {
            VisionCone vc = visionCone.GetComponent<VisionCone>();
            if (vc != null)
                vc.SetView(viewDistance, viewAngle);
        }
    }

    protected virtual void Update()
    {
        if (visionCone != null)
            visionCone.SetActive(state == EnemyState.Default);

        if (animator != null)
            animator.SetBool("IsChasing", state == EnemyState.Chase);

        switch (state)
        {
            case EnemyState.Default:
                DefaultBehaviour();
                if (CanSeePlayer())
                    state = EnemyState.Chase;
                break;

            case EnemyState.Chase:
                Chase();

                if (Vector3.Distance(transform.position, player.position) <= attackRange)
                {
                    state = EnemyState.Attack;
                }
                break;

            case EnemyState.Attack:
                if (animator != null)
                    animator.SetTrigger("Attack");

                agent.isStopped = true;

                PlayerController pc = player.GetComponent<PlayerController>();
                if (pc != null)
                {
                    StartCoroutine(DelayedPlayerHit(pc, "Attack"));
                }

                state = EnemyState.Idle;
                break;

            case EnemyState.Idle:
                agent.isStopped = true;
                break;
        }
    }

    private IEnumerator DelayedPlayerHit(PlayerController pc, string attackClipName)
    {
        float attackDuration = 0f;
        AnimatorClipInfo[] clips = animator.GetCurrentAnimatorClipInfo(0);

        foreach (var clipInfo in clips)
        {
            if (clipInfo.clip.name == attackClipName)
            {
                attackDuration = clipInfo.clip.length;
                break;
            }
        }

        yield return new WaitForSeconds(attackDuration);

        pc.FaceTowards(transform.position);

        pc.TriggerHitAnimation(transform);
    }

    protected abstract void OnEnterDefault();
    protected abstract void DefaultBehaviour();

    protected void Chase()
    {
        if (!player) return;

        agent.isStopped = false;
        agent.speed = runSpeed;

        if (Vector3.Distance(lastDestination, player.position) > 0.1f)
        {
            agent.SetDestination(player.position);
            lastDestination = player.position;
        }
    }

    private bool CanSeePlayer()
    {
        if (!player) return false;

        Vector3 dirToPlayer = (player.position - transform.position).normalized;
        float distToPlayer = Vector3.Distance(transform.position, player.position);

        if (distToPlayer < viewDistance)
        {
            float angle = Vector3.Angle(transform.forward, dirToPlayer);
            if (angle < viewAngle / 2f)
            {
                if (!Physics.Raycast(transform.position + Vector3.up * 1.5f, dirToPlayer, distToPlayer, obstructionMask))
                    return true;
            }
        }
        return false;
    }
}
