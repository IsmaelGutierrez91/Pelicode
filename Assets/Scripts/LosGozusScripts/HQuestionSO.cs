using UnityEngine;

[CreateAssetMenu(fileName = "HQuestionSO", menuName = "MiniGameData/HQuestionSO")]
public class HQuestionSO : ScriptableObject
{
    public string Question;
    public string CorrectAnswer;
    public string[] GoodAnswer;
}