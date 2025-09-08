using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public Door[] linkedDoors; 

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Chiave raccolta: " + gameObject.name);

            foreach (Door door in linkedDoors)
            {
                if (door != null)
                    door.OpenDoor();
            }

            Destroy(gameObject); 
        }
    }
}
