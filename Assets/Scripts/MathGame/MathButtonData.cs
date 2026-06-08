using System;
using TMPro;
using UnityEngine;

public class MathButtonData : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI buttonText;
    [SerializeField] bool correctAnswer = false;

    [SerializeField] TMP_InputField inputField;
    int correctrFreeAnswer;
    public static event Action<int, string> OnAnswer;
    public void SetData(int buttonText, bool correctAnswer)
    {
        this.buttonText.text = buttonText.ToString();
        this.correctAnswer = correctAnswer;
    }
    public void SetWriteOption(int answer)
    {
        correctrFreeAnswer = answer;
    }
    public void OnActionButton()
    {
        if (correctAnswer == true)
        {
            Debug.Log("Respuesta correcta");
            OnAnswer?.Invoke(1, "Correcto");
            //gana puntos
        }
        else
        {
            Debug.Log("Respuesta incorrecta");
            OnAnswer?.Invoke(0, "Incorrecto");
        }
    }
    public void OnActionFreeButton()
    {
        if (int.Parse(inputField.text) == correctrFreeAnswer)
        {
            Debug.Log("Respuesta correcta");
            OnAnswer?.Invoke(1, "Correcto");
            //gana puntos
        }
        else
        {
            Debug.Log("Respuesta incorrecta");
            OnAnswer?.Invoke(0, "Incorrecto");
        }
    }

}
