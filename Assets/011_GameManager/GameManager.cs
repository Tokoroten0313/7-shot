using UnityEngine;
using static GamesettingManager;

public class GameManager : MonoBehaviour
{
    [Header("対戦キャラクター")]
    [SerializeField] private GameObject Player1;
    [SerializeField] private GameObject Player2;
    [SerializeField] private GameObject Enemy;


    public float GameTime { get; private set; }

    //Player1のスコア
    public float Player1Score = 0;
    //Player2のスコア
    public float Player2Score = 0;

    //ポーズしているかしていないか？
    private bool IsPaused = false;

    void Start()
    {
        InitializeGameMode();
        
    }

    void Update()
    {
        if (!IsPaused)
        {
            GetPlayerScore();
            GetEnemyScore();
            GetTime();
            Pause();
            TimeAdd();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            IsPaused = !IsPaused;
            Time.timeScale = IsPaused ? 0f : 1f;
        }
    }

    private void GetPlayerScore()
    {

    }

    private void GetEnemyScore()
    {

    }

    private void TimeAdd()
    {
        /*
        if (GameTime <= 60)
        {
            GameTime += Time.deltaTime;
        }*/
        //上記より正確な時間制限
        GameTime += Time.deltaTime;
        GameTime = Mathf.Min(GameTime, 60f);

    }

    private void GetTime()
    {

    }

    private void Pause()
    {

    }

    private void InitializeGameMode()
    {
        if (GamesettingManager.SelectedMode == GameMode.CPU)
        {
            Player1.SetActive(true);
            Player2.SetActive(false);
            Enemy.SetActive(true);
        }
        else if (GamesettingManager.SelectedMode == GameMode.PvP)
        {
            Player1.SetActive(true);
            Player2.SetActive(true);
            Enemy.SetActive(false);
        }
    }

}
