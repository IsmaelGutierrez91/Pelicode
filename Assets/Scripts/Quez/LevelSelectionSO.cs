using UnityEngine;

[CreateAssetMenu(fileName = "LevelSelectionSO", menuName = "MiniGameData/LevelSelectionSO")]
public class LevelSelectionSO : ScriptableObject
{
    public int difficultyLevel = 1; // 1 = Facil, 2 = Medio, 3 = Dificil
    public bool isCompetitiveMode = false; // true = modo competitivo, false = modo normal
}