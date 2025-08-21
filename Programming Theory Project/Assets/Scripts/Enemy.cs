using UnityEngine;

public class Enemy : MonoBehaviour
{
    protected Rigidbody enemyRb;
    protected GameObject player;

    protected float speed = 3.0f;

    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        player = GameObject.Find("Player");
    }

    void Update()
    {
        EnemyMovement();

        DestroyFallenEnemy();
    }

    public virtual void EnemyMovement()
    {
        Vector3 lookDirection = (player.transform.position - transform.position).normalized;

        enemyRb.AddForce(lookDirection * speed);
    }

    private void DestroyFallenEnemy()
    {
        if (transform.position.y < -10)
        {
            Destroy(gameObject);
        }
    }

}
