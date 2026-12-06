using UnityEngine;

public class GameModeManager : MonoBehaviour
{
    public enum GameMode
    {
        Survival,
        HideAndSeek,
        BeTheMonster,
        FreeRoam
    }

    public GameMode currentMode = GameMode.Survival;

    public FrostMonster monster;

    public void SetMode(GameMode newMode)
    {
        currentMode = newMode;

        if (monster != null)
        {
            monster.beTheMonster =
                currentMode == GameMode.BeTheMonster;
        }
    }
}
