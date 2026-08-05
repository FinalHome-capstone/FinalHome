using System.Net.Sockets;
using Unity.VisualScripting;
using UnityEngine;

public class BulletProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private int damage = 2;
    [SerializeField] private float lifeTime = 2f;

    private Vector2 moveDirection;
    private Vector2 attackerPosition;

    public void Initialize(Vector2 direction, Vector2 shooterPosition)
    {
        moveDirection = direction.normalized;
        attackerPosition = shooterPosition;

        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += (Vector3)(moveDirection * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        EnemySlime enemy = collision.GetComponentInParent<EnemySlime>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage, attackerPosition);
            Destroy(gameObject);
            return;
        }

        //Destroy bullet if hits ground/wall
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
