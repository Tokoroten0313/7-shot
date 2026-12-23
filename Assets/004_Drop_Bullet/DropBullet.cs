using UnityEngine;

public class DropBullet : MonoBehaviour
{
    private SpawnManager spawnManager;

    void Start()
    { 
        //リスト取得のため
        spawnManager = FindAnyObjectByType<SpawnManager>();

    }

    void Update()
    {

    }

    private void DropBulletCollision()
    {

    }

    // プレイヤーとドロップバレットの衝突処理
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //プレイヤーかエネミーのタグチェック
        if (collision.gameObject.CompareTag("Player"))
        {
            // 衝突したPlayerのスクリプトを取得
            Player playerScript = collision.GetComponentInParent<Player>();

            if (playerScript == null) return;

            // プレイヤーが弾を持っていなければ、ドロップバレットを消す
            if (!playerScript.HaveBullet)
            {
                playerScript.HaveBullet = true;
                spawnManager.RemoveDropBullet(this);
                Destroy(gameObject);
            }
        }
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            // 衝突したEnemyのスクリプトを取得
            Enemy enemyScript = collision.GetComponentInParent<Enemy>();

            if (enemyScript == null) return;

            // プレイヤーが弾を持っていなければ、ドロップバレットを消す
            if (!enemyScript.HaveBullet)
            {
                enemyScript.HaveBullet = true;
                spawnManager.RemoveDropBullet(this);
                Destroy(gameObject);
            }
        }
        
    }
}
