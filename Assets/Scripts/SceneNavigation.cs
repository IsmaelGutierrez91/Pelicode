using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigation : MonoBehaviour
{
    [Header("Level Selection")]
    public LevelSelectionSO levelSelectionSO;

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadGameWithDifficulty(string difficulty)
    {
        if (levelSelectionSO != null)
        {
            switch (difficulty)
            {
                case "Easy":
                    levelSelectionSO.difficultyLevel = 1;
                    break;
                case "Medium":
                    levelSelectionSO.difficultyLevel = 2;
                    break;
                case "Hard":
                    levelSelectionSO.difficultyLevel = 3;
                    break;
                default:
                    levelSelectionSO.difficultyLevel = 1;
                    break;
            }

            // Cargar la escena según el modo
            if (levelSelectionSO.isCompetitiveMode)
            {
                SceneManager.LoadScene("CompetitiveScene");
            }
            else
            {
                SceneManager.LoadScene("GameScene");
            }
        }
        else
        {
            Debug.LogError("LevelSelectionSO no asignado en SceneNavigation");
        }
    }

    public void LoadMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}