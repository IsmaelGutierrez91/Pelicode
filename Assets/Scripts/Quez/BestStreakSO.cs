using UnityEngine;

[CreateAssetMenu(fileName = "BestStreakSO", menuName = "MiniGameData/BestStreakSO")]
public class BestStreakSO : ScriptableObject
{
    public int bestStreak = 0;

    // Método para actualizar la mejor racha
    public void UpdateBestStreak(int newStreak)
    {
        if (newStreak > bestStreak)
        {
            bestStreak = newStreak;
            Debug.Log("¡Nueva mejor racha! " + bestStreak);
        }
    }

    // Método para reiniciar (opcional)
    public void ResetBestStreak()
    {
        bestStreak = 0;
        Debug.Log("Mejor racha reiniciada a 0");
    }
}