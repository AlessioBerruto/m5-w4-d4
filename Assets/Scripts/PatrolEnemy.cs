using UnityEngine;

public class PatrolEnemy : AbstractEnemyBase
{
    public Transform[] waypoints;
    private int currentPoint = 0;
    private int direction = 1; 

    protected override void OnEnterDefault()
    {
        agent.speed = walkSpeed;
        GoToNextPoint();
    }

    protected override void DefaultBehaviour()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.3f)
        {
            GoToNextPoint();
        }
    }

    void GoToNextPoint()
    {
        if (waypoints.Length == 0) return;

        agent.destination = waypoints[currentPoint].position;

        currentPoint += direction;

        if (currentPoint >= waypoints.Length)
        {
            currentPoint = waypoints.Length - 2; 
            direction = -1;
        }
        else if (currentPoint < 0)
        {
            currentPoint = 1; 
            direction = 1;
        }
    }

    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Gizmos.color = Color.yellow;
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] != null)
            {
                Gizmos.DrawSphere(waypoints[i].position, 0.2f);

                if (i + 1 < waypoints.Length && waypoints[i + 1] != null)
                    Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
            }
        }
    }
}
