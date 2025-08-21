using UnityEngine;

public class BossEnemy : Enemy
{
    public override void EnemyMovement()
    {
        Vector3 lookDirection = (player.transform.position - transform.position).normalized;

        enemyRb.AddForce(lookDirection * speed * 2);
    }
}
