using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class GameManager : MonoBehaviour
{
    [Header("Level Configuration")]
    public LevelSelectionSO levelSelectionSO;

    [Header("Question Lists")]
    public QuestionSO[] easyQuestions;
    public MQuestionSO[] mediumQuestions;
    public HQuestionSO[] hardQuestions;

    [Header("Question Count per Level")]
    public int easyQuestionCount = 10;
    public int mediumQuestionCount = 5;
    public int hardQuestionCount = 5;

    [Header("Timer Settings")]
    public float easyTimerSeconds = 30f;
    public float mediumTimerSeconds = 20f;
    public float hardTimerSeconds = 15f;

    [Header("References")]
    public UIManager uiManager;

    private List<object> currentQuestions = new List<object>();
    private int currentQuestionIndex = 0;
    private int correctAnswers = 0;
    private int totalQuestions = 0;
    private bool isGameOver = false;
    private float currentTimerValue = 0f;
    private bool isAnswering = false;

    public object CurrentQuestion => currentQuestionIndex < currentQuestions.Count ? currentQuestions[currentQuestionIndex] : null;
    public int TotalQuestions => totalQuestions;
    public int CorrectAnswers => correctAnswers;
    public bool IsGameOver => isGameOver;
    public bool IsAnswering => isAnswering;

    void Start()
    {
        if (levelSelectionSO == null)
        {
            Debug.LogError("LevelSelectionSO no asignado en GameManager");
            return;
        }

        if (uiManager == null)
        {
            Debug.LogError("UIManager no asignado en GameManager");
            return;
        }

        InitializeGame();
    }

    void InitializeGame()
    {
        PrepareQuestions();
        ShuffleQuestions();

        totalQuestions = currentQuestions.Count;
        correctAnswers = 0;
        currentQuestionIndex = 0;
        isGameOver = false;
        isAnswering = false;
        currentTimerValue = GetTimerForCurrentLevel();

        ShowCurrentQuestion();
    }

    void PrepareQuestions()
    {
        currentQuestions.Clear();

        int difficulty = levelSelectionSO.difficultyLevel;

        switch (difficulty)
        {
            case 1:
                AddEasyQuestions();
                break;
            case 2:
                AddEasyQuestions();
                AddMediumQuestions();
                break;
            case 3:
                AddEasyQuestions();
                AddMediumQuestions();
                AddHardQuestions();
                break;
            default:
                AddEasyQuestions();
                break;
        }

        if (currentQuestions.Count > 0)
        {
            int maxQuestions = GetMaxQuestionsForDifficulty();
            if (currentQuestions.Count > maxQuestions)
            {
                currentQuestions = currentQuestions.Take(maxQuestions).ToList();
            }
        }
    }

    void AddEasyQuestions()
    {
        if (easyQuestions != null && easyQuestions.Length > 0)
        {
            var shuffled = easyQuestions.OrderBy(x => Random.value).Take(easyQuestionCount);
            currentQuestions.AddRange(shuffled);
        }
    }

    void AddMediumQuestions()
    {
        if (mediumQuestions != null && mediumQuestions.Length > 0)
        {
            var shuffled = mediumQuestions.OrderBy(x => Random.value).Take(mediumQuestionCount);
            currentQuestions.AddRange(shuffled);
        }
    }

    void AddHardQuestions()
    {
        if (hardQuestions != null && hardQuestions.Length > 0)
        {
            var shuffled = hardQuestions.OrderBy(x => Random.value).Take(hardQuestionCount);
            currentQuestions.AddRange(shuffled);
        }
    }

    int GetMaxQuestionsForDifficulty()
    {
        int difficulty = levelSelectionSO.difficultyLevel;

        switch (difficulty)
        {
            case 1: return easyQuestionCount;
            case 2: return easyQuestionCount + mediumQuestionCount;
            case 3: return easyQuestionCount + mediumQuestionCount + hardQuestionCount;
            default: return 10;
        }
    }

    void ShuffleQuestions()
    {
        for (int i = 0; i < currentQuestions.Count; i++)
        {
            var temp = currentQuestions[i];
            int randomIndex = Random.Range(i, currentQuestions.Count);
            currentQuestions[i] = currentQuestions[randomIndex];
            currentQuestions[randomIndex] = temp;
        }
    }

    void ShowCurrentQuestion()
    {
        if (currentQuestionIndex >= currentQuestions.Count)
        {
            EndGame();
            return;
        }

        isAnswering = false;
        var currentQuestion = currentQuestions[currentQuestionIndex];
        float timer = GetTimerForCurrentLevel();
        currentTimerValue = timer;

        uiManager.ShowQuestion(currentQuestion, timer);
    }

    float GetTimerForCurrentLevel()
    {
        int difficulty = levelSelectionSO.difficultyLevel;

        switch (difficulty)
        {
            case 1: return easyTimerSeconds;
            case 2: return mediumTimerSeconds;
            case 3: return hardTimerSeconds;
            default: return 30f;
        }
    }

    public void AnswerQuestion(bool isCorrect)
    {
        if (isGameOver || isAnswering) return;

        isAnswering = true;
        uiManager.StopTimer();

        if (isCorrect)
        {
            correctAnswers++;
        }

        StartCoroutine(NextQuestionAfterDelay());
    }

    IEnumerator NextQuestionAfterDelay()
    {
        yield return new WaitForSeconds(1.5f);
        currentQuestionIndex++;
        ShowCurrentQuestion();
    }

    public void AnswerHardQuestion(string userAnswer)
    {
        if (isGameOver || isAnswering || CurrentQuestion == null) return;

        var hardQuestion = CurrentQuestion as HQuestionSO;
        if (hardQuestion == null)
        {
            Debug.LogError("La pregunta actual no es de tipo HQuestionSO");
            return;
        }

        bool isCorrect = false;
        string normalizedUserAnswer = userAnswer.Trim().ToLower();
        string normalizedCorrectAnswer = hardQuestion.CorrectAnswer.Trim().ToLower();

        if (normalizedUserAnswer == normalizedCorrectAnswer)
        {
            isCorrect = true;
        }
        else
        {
            if (hardQuestion.GoodAnswer != null)
            {
                foreach (string goodAnswer in hardQuestion.GoodAnswer)
                {
                    if (normalizedUserAnswer == goodAnswer.Trim().ToLower())
                    {
                        isCorrect = true;
                        break;
                    }
                }
            }
        }

        uiManager.ShowFeedback(isCorrect, isCorrect ? "Correcto!" : "Incorrecto");
        AnswerQuestion(isCorrect);
    }

    public void OnTimerEnd()
    {
        if (isGameOver || isAnswering) return;

        isAnswering = true;
        uiManager.ShowFeedback(false, "Tiempo agotado!");
        StartCoroutine(NextQuestionAfterDelay());
    }

    void EndGame()
    {
        isGameOver = true;
        uiManager.ShowResults(correctAnswers, totalQuestions);
    }

    public void RestartGame()
    {
        InitializeGame();
    }

    public void UpdateTimerValue(float value)
    {
        currentTimerValue = value;
    }
}