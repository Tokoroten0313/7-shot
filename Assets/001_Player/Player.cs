using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{
    //定数
    //弾のチャージタイム
    private static float CHARGE_TIME = 1;

    //行動制限
    [Header("移動可能範囲")]
    [SerializeField] private float MinX = -8.4f;
    [SerializeField] private float MaxX = -0.4f;
    [SerializeField] private float MinY = -4.4f;
    [SerializeField] private float MaxY = 4.4f;

    //プレイヤーの速度
    [SerializeField] private float PlayerSpeed = 2;


    //以下弾の変数
    //弾のオブジェクト
    public GameObject Bullet;

    //弾の発射までのインターバル用変数
    private float ShotTimer = 0.0f;

    //現在発射可能か
    [SerializeField] private bool EnableShot = false;

    //チャージショットタイム
    private float ChargeTimer = 0.0f;

    //7shotカウント
    [SerializeField] private int ShotCount = 0;

    // プレイヤーがバレットを所持しているかどうか
    public bool HaveBullet = false;

    //弾のオブジェクト取得
    public Bullet bullet;

    //プレイヤーのフェード状態
    private bool isBlinking = false;

    [Header("弾の生成位置")]
    [SerializeField] private float StraightSpawnDistance = 1.2f;
    [SerializeField] private float DiagonalSpawnDistance = 1.5f;

    [Header("操作設定")]
    [SerializeField] private KeyCode UpKey;
    [SerializeField] private KeyCode DownKey;
    [SerializeField] private KeyCode LeftKey;
    [SerializeField] private KeyCode RightKey;
    [SerializeField] private KeyCode ShotKey;

    //プレイヤー1とプレイヤー2の判別変数
    [SerializeField] private bool IsPlayer1;

    void Start()
    {
        
    }
 
    void Update()
    {
        if (!isBlinking)
        {
            PlayerMove();
            PlayerShot();
        }
        
        PlayerCollison();
    }

    void PlayerMove()
    {
        //x,y,z 宣言　　(x,y,z) = (0,0,0)         
        Vector3 move = Vector3.zero;

        
        if (Input.GetKey(UpKey))
        {
            move += Vector3.up;
        }

        if (Input.GetKey(DownKey))
        {
            move += Vector3.down;
        }

        if (Input.GetKey(LeftKey))
        {
            move += Vector3.left;
        }

        if (Input.GetKey(RightKey))
        {
            move += Vector3.right;
        }

        // 移動処理
        Vector3 nextPosition = transform.position
            + move * PlayerSpeed * Time.deltaTime;

        // 移動可能範囲に収める
        nextPosition.x = Mathf.Clamp(nextPosition.x, MinX, MaxX);
        nextPosition.y = Mathf.Clamp(nextPosition.y, MinY, MaxY);

        transform.position = nextPosition;
    }

    private void PlayerShot()
    {
        //ShotTimerの加算
        ShotTimer += Time.deltaTime;

        //発射可能にするまでの処理
        if (EnableShot == false && ShotTimer >= 1.00)
        {
            EnableShot = true;
        }

        if (Input.GetKey(ShotKey))
        {
            ChargeTimer += Time.deltaTime;
        }

        if ((Input.GetKeyUp(ShotKey)) && (EnableShot == true) && (HaveBullet == true))
        {
            //入力されている移動の角度の取得
            bullet.PlayerVectorX = Input.GetAxisRaw("Horizontal") ;
            bullet.PlayerVectorY = Input.GetAxisRaw("Vertical") ;
            bullet.BulletSpeedMagnification = 3;

            //弾の生成位置をずらすため
            Vector2 shotAngle = new Vector2(bullet.PlayerVectorX, bullet.PlayerVectorY);
            
            // プレイヤーから離す距離
            
            if (shotAngle == Vector2.zero)
            {
                if (IsPlayer1)
                {
                    shotAngle = Vector2.right;
                }
                else
                {
                    shotAngle = Vector2.left;
                }
            }

            // 斜め方向かどうか判定
            bool isDiagonal = shotAngle.x != 0 && shotAngle.y != 0;

            // 生成距離を決定
            float spawnDistance = isDiagonal
                ? DiagonalSpawnDistance
                : StraightSpawnDistance;


            // 方向を正規化
            shotAngle.Normalize();
            // 発射位置を計算
            Vector3 spawnPosition = transform.position
                + (Vector3)(shotAngle * spawnDistance);

            //通常弾の処理
            if (ChargeTimer < CHARGE_TIME && ShotCount != 6)
            {
                
                ShotTimer = 0.0f;
                EnableShot = false;
                HaveBullet = false;
                ShotCount++;
                bullet.BulletBoundLimit = 5;

                GameObject newBullet = Instantiate(Bullet, spawnPosition, Quaternion.identity);

                Bullet bulletScript = newBullet.GetComponent<Bullet>();
                bulletScript.SetOwner(IsPlayer1);
            }
            //チャージショットの処理
            else if (ChargeTimer > 1.0 && ShotCount != 6)
            {
                PlayerShot_c(spawnPosition);
            }
            //7shot
            else if (ShotCount == 6)
            {
                PlayerShot_7(spawnPosition);
            }
            ChargeTimer = 0.0f;

        }

        
        
    }

    private void PlayerCollison()
    {
        PlayerAnimation();
    }

    private void PlayerShot_c(Vector3 spawnPosition)
    {
        
        ShotTimer = 0.0f;
        EnableShot = false;
        HaveBullet = false;
        ShotCount++;
        bullet.BulletBoundLimit = 10;
        bullet.BulletSpeedMagnification = 4.5f;
        GameObject newBullet = Instantiate(Bullet, spawnPosition, Quaternion.identity);
        Bullet bulletScript = newBullet.GetComponent<Bullet>();
        bulletScript.SetOwner(IsPlayer1);
    }

    private void PlayerShot_7(Vector3 spawnPosition)
    {
        ShotTimer = 0.0f;
        EnableShot = false;
        HaveBullet = false;
        ShotCount = 0;
        bullet.BulletBoundLimit = 200;
        bullet.BulletSpeedMagnification = 6.0f;
        GameObject newBullet = Instantiate(Bullet, spawnPosition, Quaternion.identity);
        Bullet bulletScript = newBullet.GetComponent<Bullet>();
        bulletScript.SetOwner(IsPlayer1);
    }

    private void PlayerAnimation()
    {

    }

    // 自分自身を点滅描写する
    private void StartBlink()
    {
        if (isBlinking) return;

        Renderer rend = GetComponent<Renderer>();

        if (rend != null)
        {
            StartCoroutine(BlinkCoroutine(rend));
        }
    }

    private IEnumerator BlinkCoroutine(Renderer rend)
    {
        float blinkDuration = 2f;     
        float blinkInterval = 0.2f;
          

        float elapsed = 0f;
        bool visible = true;
        isBlinking = true;

        while (elapsed < blinkDuration)
        {
            visible = !visible;
            rend.enabled = visible;

            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        // 最後は必ず表示状態に戻す
        isBlinking = false;
        rend.enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("bullet"))
        {
            StartBlink();
            Destroy(collision.gameObject) ;
        }
        
    }

}
