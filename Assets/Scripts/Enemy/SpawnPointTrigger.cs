using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class SpawnPointTrigger : MonoBehaviour
{
    [HideInInspector] public EnemySpawner spawner;
    [HideInInspector] public Vector3Int cell;
    [HideInInspector] public float lastUsed = -999f;
    [HideInInspector] public GameObject currentEnemy;   // this point's enemy, if any

    //private void OnTriggerEnter2D(Collider2D other)
    //{
    //    if (other.CompareTag("Player"))
    //        spawner.OnPlayerNearPoint(this);
    //}
    private void OnTriggerStay2D(Collider2D other)
    {
        if (spawner == null) return;

        Rigidbody2D body = other.attachedRigidbody;
        if (body != null && body.CompareTag("Player"))
        {
            spawner.OnPlayerNearPoint(this);
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = currentEnemy != null ? Color.red : Color.green;
        Gizmos.DrawSphere(transform.position, 0.4f);
    }
}
