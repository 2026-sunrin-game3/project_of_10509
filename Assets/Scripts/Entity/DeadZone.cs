using UnityEngine;

public class DeadZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        EntityDead dead = other.GetComponent<EntityDead>();
        if (dead != null)
            dead.Fall();
    }
}
