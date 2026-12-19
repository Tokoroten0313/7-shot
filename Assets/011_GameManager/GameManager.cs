using UnityEngine;
using static GamesettingManager;

public class GameManager : MonoBehaviour
{
    public float GameTime { get; private set; }

    //Player1のスコア
    public float Player1Score = 0;
    //Player2のスコア
    public float Player2Score = 0;

    //ポーズしているかしていないか？
    private bool IsPaused = false;

    void Start()
    {
        if (GamesettingManager.SelectedMode == GamesettingManager.GameMode.CPU)
        {
            // CPU対戦
        }
        else if (GamesettingManager.SelectedMode == GamesettingManager.GameMode.PvP)
        {
            // PvP対戦
        }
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

        if (Input.GetKey(KeyCode.Escape))
        {
            IsPaused = true;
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
        GameTime = Mathf.Min(GameTime, 60f);

    }

    private void GetTime()
    {

    }

    private void Pause()
    {

    }

}
