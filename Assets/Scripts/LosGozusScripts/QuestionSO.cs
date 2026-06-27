using UnityEngine;

[CreateAssetMenu(fileName = "EQuestionSO", menuName = "MiniGameData/EQuestionSO")]
public class QuestionSO : ScriptableObject
{
    public string Question;
    public string CorrectAnswer;
    public string[] IncorrectAnswers = new string[9];
}