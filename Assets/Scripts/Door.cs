using UnityEngine;
using UnityEngine.AI;

public class Door : MonoBehaviour
{
    [Header("Apertura")]
    public float openSpeed = 2f;       
    public float openAngle = 90f;      
    public Vector3 openAxis = Vector3.up; 

    private bool isOpen = false;
    private Quaternion closedRotation;
    private Quaternion targetRotation;
    private NavMeshObstacle obstacle;

    void Start()
    {
        closedRotation = transform.rotation;
        targetRotation = closedRotation;

        obstacle = GetComponent<NavMeshObstacle>();
        if (obstacle == null)
            Debug.LogWarning("Manca NavMeshObstacle sulla porta: " + gameObject.name);
    }

    void Update()
    {
        if (isOpen)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * openSpeed);
        }
    }

    public void OpenDoor()
    {
        if (isOpen) return;
        isOpen = true;

        targetRotation = closedRotation * Quaternion.AngleAxis(openAngle, openAxis);

        if (obstacle != null)
            StartCoroutine(DisableObstacleAfterDelay(0.2f));

        Debug.Log("Porta aperta : " + gameObject.name);
    }

    private System.Collections.IEnumerator DisableObstacleAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        obstacle.enabled = false;
    }
}
