using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class CompetitiveGameManager : MonoBehaviour
{
    [Header("Question Lists")]
    public QuestionSO[] easyQuestions;
    public MQuestionSO[] mediumQuestions;
    public HQuestionSO[] hardQuestions;

    [Header("Timer Settings")]
    public float timerSeconds = 15f;

    [Header("References")]
    public CompetitiveUIManager uiManager;
    public BestStreakSO bestStreakSO;

    // Estado del juego
    private List<object> allQuestions = new List<object>();
    private List<object> remainingQuestions = new List<object>();
    private int currentQuestionIndex = 0;
    private int streak = 0;
    private int finalStreak = 0; // ← NUEVO: Guarda la racha final antes de reiniciar
    private bool isGameOver = false;
    private float currentTimerValue = 0f;
    private bool isAnswering = false;

    public object CurrentQuestion => currentQuestionIndex < remainingQuestions.Count ? remainingQuestions[currentQuestionIndex] : null;
    public int Streak => streak;
    public int BestStreak => bestStreakSO != null ? bestStreakSO.bestStreak : 0;
    public bool IsGameOver => isGameOver;
    public bool IsAnswering => isAnswering;

    void Start()
    {
        if (uiManager == null)
        {
            Debug.LogError("UIManager no asignado en CompetitiveGameManager");
            return;
        }

        if (bestStreakSO == null)
        {
            Debug.LogError("BestStreakSO no asignado en CompetitiveGameManager");
            return;
        }

        InitializeGame();
    }

    void InitializeGame()
    {
        LoadAllQuestions();

        remainingQuestions = new List<object>(allQuestions);
        ShuffleQuestions(remainingQuestions);

        streak = 0;
        finalStreak = 0; // ← Reiniciar racha final
        currentQuestionIndex = 0;
        isGameOver = false;
        isAnswering = false;
        currentTimerValue = timerSeconds;

        uiManager.UpdateStreakDisplay(streak, bestStreakSO.bestStreak);

        ShowCurrentQuestion();
    }

    void LoadAllQuestions()
    {
        allQuestions.Clear();

        if (easyQuestions != null)
        {
            foreach (var q in easyQuestions)
            {
                allQuestions.Add(q);
            }
        }

        if (mediumQuestions != null)
        {
            foreach (var q in mediumQuestions)
            {
                allQuestions.Add(q);
            }
        }

        if (hardQuestions != null)
        {
            foreach (var q in hardQuestions)
            {
                allQuestions.Add(q);
            }
        }
    }

    void ShuffleQuestions(List<object> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            var temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    void ShowCurrentQuestion()
    {
        if (currentQuestionIndex >= remainingQuestions.Count)
        {
            // ✅ VICTORIA: Guardar la racha actual como final
            finalStreak = streak;
            EndGame(true);
            return;
        }

        isAnswering = false;
        var currentQuestion = remainingQuestions[currentQuestionIndex];
        currentTimerValue = timerSeconds;

        uiManager.ShowQuestion(currentQuestion, timerSeconds);
    }

    public void AnswerQuestion(bool isCorrect)
    {
        if (isGameOver || isAnswering) return;

        isAnswering = true;
        uiManager.StopTimer();

        if (isCorrect)
        {
            streak++;

            if (streak > bestStreakSO.bestStreak)
            {
                bestStreakSO.UpdateBestStreak(streak);
            }

            uiManager.UpdateStreakDisplay(streak, bestStreakSO.bestStreak);
            uiManager.ShowFeedback(true, "Correcto! Racha: " + streak);

            StartCoroutine(NextQuestionAfterDelay());
        }
        else
        {
            // ❌ FALLO: Guardar la racha actual como final ANTES de reiniciar
            finalStreak = streak;

            streak = 0;
            uiManager.UpdateStreakDisplay(streak, bestStreakSO.bestStreak);
            uiManager.ShowFeedback(false, "Incorrecto! Fin de la racha");

            StartCoroutine(GameOverAfterDelay());
        }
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

        AnswerQuestion(isCorrect);
    }

    IEnumerator NextQuestionAfterDelay()
    {
        yield return new WaitForSeconds(1.5f);
        currentQuestionIndex++;
        ShowCurrentQuestion();
    }

    IEnumerator GameOverAfterDelay()
    {
        yield return new WaitForSeconds(1.5f);
        EndGame(false);
    }

    public void OnTimerEnd()
    {
        if (isGameOver || isAnswering) return;

        isAnswering = true;

        // ⏰ TIEMPO AGOTADO: Guardar la racha actual como final ANTES de reiniciar
        finalStreak = streak;

        streak = 0;
        uiManager.UpdateStreakDisplay(streak, bestStreakSO.bestStreak);
        uiManager.ShowFeedback(false, "Tiempo agotado! Fin de la racha");

        StartCoroutine(GameOverAfterDelay());
    }

    void EndGame(bool isVictory)
    {
        isGameOver = true;
        uiManager.StopTimer();

        // ✅ Mostrar resultados con la racha final guardada
        uiManager.ShowResults(finalStreak, bestStreakSO.bestStreak, isVictory);
    }

    public void RestartGame()
    {
        streak = 0;
        finalStreak = 0;
        currentQuestionIndex = 0;
        isGameOver = false;
        isAnswering = false;

        remainingQuestions = new List<object>(allQuestions);
        ShuffleQuestions(remainingQuestions);
        currentTimerValue = timerSeconds;

        uiManager.UpdateStreakDisplay(streak, bestStreakSO.bestStreak);
        ShowCurrentQuestion();
    }

    public void UpdateTimerValue(float value)
    {
        currentTimerValue = value;
    }
}