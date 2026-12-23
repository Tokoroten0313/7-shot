using UnityEngine;

public class GamesettingManager : MonoBehaviour
{
    public enum GameMode
    {
        CPU,
        PvP
    }

    //デフォルトはCPUのモードを選択する
    //public static GameMode SelectedMode = GameMode.CPU;
    public static GameMode SelectedMode = GameMode.PvP;
}
