using UnityEngine;

public class SentryEnemy : AbstractEnemyBase
{
    public float rotateInterval = 2f;
    public float rotateSpeed = 90f; 
    private float timer = 0f;
    private float targetRotation;

    protected override void OnEnterDefault()
    {
        agent.isStopped = true; 
        targetRotation = transform.eulerAngles.y;
    }

    protected override void DefaultBehaviour()
    {
        timer += Time.deltaTime;
        if (timer >= rotateInterval)
        {
            targetRotation += 90f; 
            timer = 0f;
        }

        float newY = Mathf.MoveTowardsAngle(transform.eulerAngles.y, targetRotation, rotateSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0, newY, 0);
    }
}
