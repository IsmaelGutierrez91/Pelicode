using UnityEngine;

[CreateAssetMenu(fileName = "MQuestionSO", menuName = "MiniGameData/MQuestionSO")]
public class MQuestionSO : ScriptableObject
{
    public string Question;
    [TextArea]
    public string CodeSpace;
    public string CorrectAnswer;
    public string NA_Answer;
    public string[] IncorrectAnswers = new string[9];
}