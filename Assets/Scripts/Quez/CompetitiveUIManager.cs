using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class CompetitiveUIManager : MonoBehaviour
{
    [Header("Paneles por Tipo de Pregunta")]
    public GameObject easyQuestionPanel;
    public GameObject mediumQuestionPanel;
    public GameObject hardQuestionPanel;

    [Header("Elementos Compartidos")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI feedbackText;
    public GameObject feedbackPanel;
    public TextMeshProUGUI streakText;
    public TextMeshProUGUI bestStreakText;

    [Header("Elementos - Facil")]
    public TextMeshProUGUI easyQuestionText;
    public Button[] easyAnswerButtons;
    public TextMeshProUGUI[] easyButtonTexts;

    [Header("Elementos - Medio")]
    public TextMeshProUGUI mediumQuestionText;
    public TextMeshProUGUI mediumCodeSpaceText;
    public Button[] mediumAnswerButtons;
    public TextMeshProUGUI[] mediumButtonTexts;

    [Header("Elementos - Dificil")]
    public TextMeshProUGUI hardQuestionText;
    public TMP_InputField hardAnswerInputField;
    public Button hardSubmitButton;

    [Header("Pantalla Final / Resultados")]
    public GameObject resultsPanel;
    public TextMeshProUGUI resultsStreakText;
    public TextMeshProUGUI resultsBestStreakText;
    public TextMeshProUGUI resultsMensaje;
    public Button returnToMenuButton;

    [Header("Timer")]
    public float timerUpdateInterval = 0.1f;

    [Header("References")]
    public CompetitiveGameManager gameManager;
    public SceneNavigation sceneNavigation;

    private Coroutine timerCoroutine;
    private float currentTimer;
    private float maxTimer;
    private bool isTimerRunning = false;

    private string currentCorrectAnswer;
    private string[] currentIncorrectAnswers;

    void Start()
    {
        HideAllPanels();
        feedbackPanel.SetActive(false);
        resultsPanel.SetActive(false);

        for (int i = 0; i < easyAnswerButtons.Length; i++)
        {
            int index = i;
            easyAnswerButtons[i].onClick.AddListener(() => OnEasyButtonClick(index));
        }

        for (int i = 0; i < mediumAnswerButtons.Length; i++)
        {
            int index = i;
            mediumAnswerButtons[i].onClick.AddListener(() => OnMediumButtonClick(index));
        }

        if (hardSubmitButton != null)
        {
            hardSubmitButton.onClick.AddListener(OnSubmitHardAnswer);
        }

        if (returnToMenuButton != null)
        {
            returnToMenuButton.onClick.AddListener(OnReturnToMenu);
        }

        if (timerText != null)
        {
            timerText.text = "00";
        }

        // Inicializar textos de racha
        if (gameManager != null)
        {
            UpdateStreakDisplay(gameManager.Streak, gameManager.BestStreak);
        }
        else
        {
            UpdateStreakDisplay(0, 0);
        }
    }

    void HideAllPanels()
    {
        if (easyQuestionPanel != null)
            easyQuestionPanel.SetActive(false);

        if (mediumQuestionPanel != null)
            mediumQuestionPanel.SetActive(false);

        if (hardQuestionPanel != null)
            hardQuestionPanel.SetActive(false);
    }

    void HideAllButtons()
    {
        foreach (var btn in easyAnswerButtons)
        {
            btn.gameObject.SetActive(false);
        }

        foreach (var btn in mediumAnswerButtons)
        {
            btn.gameObject.SetActive(false);
        }
    }

    public void UpdateStreakDisplay(int streak, int bestStreak)
    {
        if (streakText != null)
        {
            streakText.text = "RACHA\n" + streak.ToString("D2");
        }

        if (bestStreakText != null)
        {
            bestStreakText.text = "MEJOR\n" + bestStreak.ToString("D2");
        }
    }

    public void ShowQuestion(object question, float timerDuration)
    {
        HideAllPanels();
        HideAllButtons();
        feedbackPanel.SetActive(false);
        resultsPanel.SetActive(false);

        StopTimer();

        maxTimer = timerDuration;
        currentTimer = timerDuration;

        if (question is QuestionSO easyQuestion)
        {
            ShowEasyQuestion(easyQuestion, timerDuration);
        }
        else if (question is MQuestionSO mediumQuestion)
        {
            ShowMediumQuestion(mediumQuestion, timerDuration);
        }
        else if (question is HQuestionSO hardQuestion)
        {
            ShowHardQuestion(hardQuestion, timerDuration);
        }
        else
        {
            Debug.LogError("Tipo de pregunta no soportado");
        }
    }

    void ShowEasyQuestion(QuestionSO question, float timerDuration)
    {
        if (easyQuestionPanel != null)
            easyQuestionPanel.SetActive(true);

        currentCorrectAnswer = question.CorrectAnswer;
        currentIncorrectAnswers = question.IncorrectAnswers;

        if (easyQuestionText != null)
            easyQuestionText.text = question.Question;

        List<string> incorrectAnswers = new List<string>();
        foreach (string incorrect in question.IncorrectAnswers)
        {
            if (!string.IsNullOrEmpty(incorrect))
            {
                incorrectAnswers.Add(incorrect);
            }
        }

        ShuffleList(incorrectAnswers);

        List<string> allAnswers = new List<string>();
        allAnswers.Add(question.CorrectAnswer);

        foreach (string incorrect in incorrectAnswers)
        {
            allAnswers.Add(incorrect);
        }

        List<int> buttonIndices = new List<int>();
        for (int i = 0; i < easyAnswerButtons.Length; i++)
        {
            buttonIndices.Add(i);
        }
        ShuffleList(buttonIndices);

        int answerIndex = 0;
        for (int i = 0; i < easyAnswerButtons.Length; i++)
        {
            int buttonPos = buttonIndices[i];

            if (answerIndex < allAnswers.Count)
            {
                easyAnswerButtons[buttonPos].gameObject.SetActive(true);
                easyButtonTexts[buttonPos].text = allAnswers[answerIndex];

                ColorBlock cb = easyAnswerButtons[buttonPos].colors;
                cb.normalColor = Color.white;
                easyAnswerButtons[buttonPos].colors = cb;
                easyAnswerButtons[buttonPos].interactable = true;

                answerIndex++;
            }
            else
            {
                easyAnswerButtons[buttonPos].gameObject.SetActive(false);
            }
        }

        StartTimer(timerDuration);
    }

    void ShowMediumQuestion(MQuestionSO question, float timerDuration)
    {
        if (mediumQuestionPanel != null)
            mediumQuestionPanel.SetActive(true);

        currentCorrectAnswer = question.CorrectAnswer;
        currentIncorrectAnswers = question.IncorrectAnswers;

        if (mediumQuestionText != null)
            mediumQuestionText.text = question.Question;

        if (mediumCodeSpaceText != null)
            mediumCodeSpaceText.text = question.CodeSpace;

        List<string> incorrectAnswers = new List<string>();

        if (!string.IsNullOrEmpty(question.NA_Answer))
        {
            incorrectAnswers.Add(question.NA_Answer);
        }

        foreach (string incorrect in question.IncorrectAnswers)
        {
            if (!string.IsNullOrEmpty(incorrect))
            {
                incorrectAnswers.Add(incorrect);
            }
        }

        ShuffleList(incorrectAnswers);

        List<string> allAnswers = new List<string>();
        allAnswers.Add(question.CorrectAnswer);

        foreach (string incorrect in incorrectAnswers)
        {
            allAnswers.Add(incorrect);
        }

        List<int> buttonIndices = new List<int>();
        for (int i = 0; i < mediumAnswerButtons.Length; i++)
        {
            buttonIndices.Add(i);
        }
        ShuffleList(buttonIndices);

        int answerIndex = 0;
        for (int i = 0; i < mediumAnswerButtons.Length; i++)
        {
            int buttonPos = buttonIndices[i];

            if (answerIndex < allAnswers.Count)
            {
                mediumAnswerButtons[buttonPos].gameObject.SetActive(true);
                mediumButtonTexts[buttonPos].text = allAnswers[answerIndex];

                ColorBlock cb = mediumAnswerButtons[buttonPos].colors;
                cb.normalColor = Color.white;
                mediumAnswerButtons[buttonPos].colors = cb;
                mediumAnswerButtons[buttonPos].interactable = true;

                answerIndex++;
            }
            else
            {
                mediumAnswerButtons[buttonPos].gameObject.SetActive(false);
            }
        }

        StartTimer(timerDuration);
    }

    void ShowHardQuestion(HQuestionSO question, float timerDuration)
    {
        if (hardQuestionPanel != null)
            hardQuestionPanel.SetActive(true);

        currentCorrectAnswer = question.CorrectAnswer;

        if (hardQuestionText != null)
            hardQuestionText.text = question.Question;

        if (hardAnswerInputField != null)
        {
            hardAnswerInputField.text = "";
            hardAnswerInputField.Select();
        }

        StartTimer(timerDuration);
    }

    // ============ MÉTODOS DE RESPUESTA ============

    void OnEasyButtonClick(int buttonIndex)
    {
        if (!isTimerRunning || gameManager == null || gameManager.IsAnswering) return;

        string selectedAnswer = easyButtonTexts[buttonIndex].text;
        bool isCorrect = selectedAnswer == currentCorrectAnswer;

        StopTimer();
        ShowButtonFeedback(easyAnswerButtons, easyButtonTexts, buttonIndex, isCorrect);

        gameManager.AnswerQuestion(isCorrect);
    }

    void OnMediumButtonClick(int buttonIndex)
    {
        if (!isTimerRunning || gameManager == null || gameManager.IsAnswering) return;

        string selectedAnswer = mediumButtonTexts[buttonIndex].text;
        bool isCorrect = selectedAnswer == currentCorrectAnswer;

        StopTimer();
        ShowButtonFeedback(mediumAnswerButtons, mediumButtonTexts, buttonIndex, isCorrect);

        gameManager.AnswerQuestion(isCorrect);
    }

    void OnSubmitHardAnswer()
    {
        if (!isTimerRunning || hardAnswerInputField == null || gameManager == null || gameManager.IsAnswering) return;

        string userAnswer = hardAnswerInputField.text;
        if (string.IsNullOrEmpty(userAnswer.Trim()))
        {
            ShowFeedback(false, "Escribe una respuesta");
            return;
        }

        StopTimer();
        gameManager.AnswerHardQuestion(userAnswer);
    }

    void ShowButtonFeedback(Button[] buttons, TextMeshProUGUI[] buttonTexts, int selectedIndex, bool isCorrect)
    {
        foreach (var btn in buttons)
        {
            if (btn.gameObject.activeSelf)
            {
                btn.interactable = false;
            }
        }

        for (int i = 0; i < buttons.Length; i++)
        {
            if (!buttons[i].gameObject.activeSelf) continue;

            ColorBlock cb = buttons[i].colors;

            if (buttonTexts[i].text == currentCorrectAnswer)
            {
                cb.normalColor = Color.green;
                cb.highlightedColor = Color.green;
                cb.selectedColor = Color.green;
            }
            else if (i == selectedIndex && !isCorrect)
            {
                cb.normalColor = Color.red;
                cb.highlightedColor = Color.red;
                cb.selectedColor = Color.red;
            }

            buttons[i].colors = cb;
        }
    }

    // ============ TIMER ============

    void StartTimer(float duration)
    {
        currentTimer = duration;
        maxTimer = duration;
        isTimerRunning = true;

        UpdateTimerDisplay(currentTimer);

        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
        }

        timerCoroutine = StartCoroutine(UpdateTimer());
    }

    IEnumerator UpdateTimer()
    {
        while (currentTimer > 0 && isTimerRunning)
        {
            currentTimer -= timerUpdateInterval;
            UpdateTimerDisplay(currentTimer);

            if (gameManager != null)
            {
                gameManager.UpdateTimerValue(currentTimer);
            }

            yield return new WaitForSeconds(timerUpdateInterval);
        }

        if (isTimerRunning && currentTimer <= 0)
        {
            OnTimerEnd();
        }
    }

    void UpdateTimerDisplay(float time)
    {
        if (timerText != null)
        {
            int seconds = Mathf.CeilToInt(time);
            timerText.text = seconds.ToString("D2");

            if (seconds > 5)
                timerText.color = Color.green;
            else if (seconds > 3)
                timerText.color = Color.yellow;
            else
                timerText.color = Color.red;
        }
    }

    void OnTimerEnd()
    {
        isTimerRunning = false;
        ShowFeedback(false, "Tiempo agotado!");

        if (gameManager != null)
        {
            gameManager.OnTimerEnd();
        }
    }

    public void StopTimer()
    {
        isTimerRunning = false;
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
        }
    }

    // ============ FEEDBACK ============

    public void ShowFeedback(bool isCorrect, string message)
    {
        feedbackPanel.SetActive(true);
        feedbackText.text = message;
        feedbackText.color = isCorrect ? Color.green : Color.red;

        StartCoroutine(HideFeedbackAfterDelay());
    }

    IEnumerator HideFeedbackAfterDelay()
    {
        yield return new WaitForSeconds(1.5f);
        feedbackPanel.SetActive(false);
    }

    // ============ RESULTADOS ============

    public void ShowResults(int streak, int bestStreak, bool isVictory)
    {
        StopTimer();

        HideAllPanels();
        HideAllButtons();
        feedbackPanel.SetActive(false);

        resultsPanel.SetActive(true);

        if (resultsStreakText != null)
        {
            resultsStreakText.text = streak.ToString("D2");
        }

        if (resultsBestStreakText != null)
        {
            resultsBestStreakText.text = bestStreak.ToString("D2");
        }

        if (resultsMensaje != null)
        {
            if (isVictory)
            {
                resultsMensaje.text = "Completaste todas las preguntas!";
            }
            else
            {
                resultsMensaje.text = "Fin de la partida!";
            }
        }
    }

    // ============ UTILIDADES ============

    void ShuffleList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            T temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    void OnReturnToMenu()
    {
        if (sceneNavigation != null)
        {
            sceneNavigation.LoadMenu();
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }
    }

    public void RestartGame()
    {
        resultsPanel.SetActive(false);
        if (gameManager != null)
        {
            gameManager.RestartGame();
        }
    }

    void OnDestroy()
    {
        foreach (var btn in easyAnswerButtons)
        {
            btn.onClick.RemoveAllListeners();
        }

        foreach (var btn in mediumAnswerButtons)
        {
            btn.onClick.RemoveAllListeners();
        }

        if (hardSubmitButton != null)
            hardSubmitButton.onClick.RemoveAllListeners();

        if (returnToMenuButton != null)
            returnToMenuButton.onClick.RemoveAllListeners();
    }
}