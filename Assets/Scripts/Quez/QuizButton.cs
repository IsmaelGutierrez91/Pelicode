using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class QuizButton : MonoBehaviour
{
    [Header("References")]
    public LevelSelectionSO levelSelectionSO;
    public string quizSceneName = "GameScene";

    void Start()
    {
        // Esto agrega el listener automáticamente al botón
        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(LoadQuiz);
        }
        else
        {
            Debug.LogError("QuizButton necesita un componente Button en el mismo GameObject");
        }
    }

    public void LoadQuiz()
    {
        if (levelSelectionSO != null)
        {
            Debug.Log("Cargando escena: " + quizSceneName);
            SceneManager.LoadScene(quizSceneName);
        }
        else
        {
            Debug.LogError("LevelSelectionSO no asignado en QuizButton");
        }
    }

    void OnDestroy()
    {
        // Limpiar listener para evitar errores
        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.RemoveListener(LoadQuiz);
        }
    }
}