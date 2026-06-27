using UnityEngine;
using TMPro;

public class DifficultySelector : MonoBehaviour
{
    [Header("References")]
    public LevelSelectionSO levelSelectionSO;
    public TextMeshProUGUI difficultyText;
    public SceneNavigation sceneNavigation;
    public TextMeshProUGUI modeText;

    [Header("Button Settings")]
    public string[] difficultyNames = { "Facil", "Medio", "Dificil" };
    public string[] modeNames = { "Normal", "Competitivo" };

    void Start()
    {
        UpdateDifficultyText();
        UpdateModeText();
    }

    public void IncreaseDifficulty()
    {
        if (levelSelectionSO == null) return;

        levelSelectionSO.difficultyLevel++;
        if (levelSelectionSO.difficultyLevel > 3)
        {
            levelSelectionSO.difficultyLevel = 1;
        }
        UpdateDifficultyText();
    }

    public void DecreaseDifficulty()
    {
        if (levelSelectionSO == null) return;

        levelSelectionSO.difficultyLevel--;
        if (levelSelectionSO.difficultyLevel < 1)
        {
            levelSelectionSO.difficultyLevel = 3;
        }
        UpdateDifficultyText();
    }

    public void ToggleMode()
    {
        if (levelSelectionSO == null) return;

        levelSelectionSO.isCompetitiveMode = !levelSelectionSO.isCompetitiveMode;
        UpdateModeText();
    }

    void UpdateDifficultyText()
    {
        if (difficultyText != null && levelSelectionSO != null)
        {
            int index = levelSelectionSO.difficultyLevel - 1;
            if (index >= 0 && index < difficultyNames.Length)
            {
                difficultyText.text = difficultyNames[index];
            }
        }
    }

    void UpdateModeText()
    {
        if (modeText != null && levelSelectionSO != null)
        {
            int index = levelSelectionSO.isCompetitiveMode ? 1 : 0;
            modeText.text = modeNames[index];
        }
    }

    public string GetDifficultyString()
    {
        if (levelSelectionSO == null) return "Easy";

        switch (levelSelectionSO.difficultyLevel)
        {
            case 1: return "Easy";
            case 2: return "Medium";
            case 3: return "Hard";
            default: return "Easy";
        }
    }

    public void PlayGame()
    {
        if (sceneNavigation != null)
        {
            string difficulty = GetDifficultyString();
            sceneNavigation.LoadGameWithDifficulty(difficulty);
        }
        else
        {
            Debug.LogError("SceneNavigation no asignado en DifficultySelector");
        }
    }
}