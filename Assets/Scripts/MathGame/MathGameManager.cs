using TMPro;
using TMPro.Examples;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

public class MathGameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI cuestionText; //Indicacion del ejercicio
    [SerializeField] private TextMeshProUGUI exercise; // Ejercicio
    [SerializeField] private MathButtonData[] answerButtons; //Botones con respuestas
    [SerializeField] private MathButtonData FreeAnswerButton; //Botones con respuestas

    [SerializeField] private TextMeshProUGUI scoreText; // Marca el total de respuestas y cuantas contesto bien
    [SerializeField] private TextMeshProUGUI feddBackText1; // Marca si la respuesta anterior fue correcta o incorrecta
    [SerializeField] private TextMeshProUGUI feddBackText2;
    private string feddback;
    [SerializeField] private TextMeshProUGUI endScoreText; //Marcador de respuesta respondidas al final del quiz
    [SerializeField] private int maxTurns;
    [SerializeField] private int currentTurn;
    [SerializeField] private int currentScore;

    [SerializeField] Image FreeAnwser;
    [SerializeField] Image MultipleAnwser;

    [SerializeField] Image endImagen;

    private void Awake()
    {
        scoreText.text = currentScore + " / " + maxTurns;
        currentTurn = 0;
        endImagen.gameObject.SetActive(false);
        FreeAnwser.gameObject.SetActive(false);
        MultipleAnwser.gameObject.SetActive(false);
        UpdateScore(0, "---");
    }
    void UpdateScore(int addScore, string answerFeedBack)
    {
        if (addScore != 0)
        {
            feddBackText2.text = "Bien hecho";
        }
        else
        {
            feddBackText2.text = feddback;
        }
            feddBackText1.text = answerFeedBack;
        currentScore += addScore;
        currentTurn++;

        scoreText.text = currentScore + " / " + maxTurns;

        if (currentTurn <= maxTurns)
        {
            MathExercice1();
        }
        else
        {
            endImagen.gameObject.SetActive(true);
            endScoreText.text = scoreText.text;
            Debug.Log("Termina el minijuego");
        }
    }

    void ShuffleButtons(MathButtonData[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            MathButtonData temp = array[i];
            array[i] = array[randomIndex];
            array[randomIndex] = temp;
        }
    }
    void MathExercice1()
    {
        feddback = "Los datos siempre se remplazan cuando se acompañan con el caracter / operacion '=', respetando el orden de las lineas de codigo.";
        cuestionText.text = (currentTurn) + ") ¿Qué resultado se imprimira en la consola?";
        string currentExrecise = "";
        //Exericicio
        int a = Random.Range(0, 10);
        int b = Random.Range(0, 10);
        int c = Random.Range(0, 10);
        currentExrecise = currentExrecise + "int a = " + a + "; \nint b = " + b + "; \nint c = " + c + ";";

        c = a + b;
        b = a + c;
        a = b + c;
        currentExrecise = currentExrecise + "\nc = a + b; \nb = a + c; \na = b + c;";

        int answer = a + b * c;
        currentExrecise = currentExrecise + "\nConsole.WriteLine(a + b * c);";

        int rnd = Random.Range(0, 2);
        if (rnd == 0)
        {
            FreeAnwser.gameObject.SetActive(false);
            MultipleAnwser.gameObject.SetActive(true);
            //Pasar datos
            ShuffleButtons(answerButtons);

            for (int i = 0; i < answerButtons.Length - 1; i++)
            {
                int falseAnwser = Random.Range(0, 200);
                if (falseAnwser == answer)
                {
                    falseAnwser = answer - 1; ;
                }
                answerButtons[i].SetData(falseAnwser, false);
            }
            answerButtons[3].SetData(answer, true);
        }
        else
        {
            FreeAnwser.gameObject.SetActive(true);
            MultipleAnwser.gameObject.SetActive(false);

            FreeAnswerButton.SetWriteOption(answer);
        }
        exercise.text = currentExrecise;
    }
    private void OnEnable()
    {
        MathButtonData.OnAnswer += UpdateScore;
    }
    private void OnDisable()
    {
        MathButtonData.OnAnswer -= UpdateScore;
    }
}
