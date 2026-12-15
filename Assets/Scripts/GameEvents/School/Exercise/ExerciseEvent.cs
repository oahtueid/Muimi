using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExerciseEvent : MonoBehaviour
{
    [SerializeField]
    ExamData examData;

    [SerializeField]
    TextMeshProUGUI questionText;

    [SerializeField]
    Transform answersContainer;
    int currentQuestionIdx = 0;
    void Awake()
    {
        examData = GameManager.Instance.GetExamOnDay(TimeManager.Instance.CurrentDay);
    }

    void Start()
    {
        InputStateManager.Instance.PushState(new RythmMinigameState());
        DisplayQuestion(examData.questions[currentQuestionIdx]);
    }

    void DisplayQuestion(Question ques)
    {
        ResetAnswer();
        questionText.text = ques.content;
        DisplayAnswer(ques);
    }

    void DisplayAnswer(Question ques)
    {
        var rand = new System.Random();
        var shuffled = ques.answers.OrderBy(x => rand.Next()).ToList();
        int idx = 0;
        foreach (Transform child in answersContainer)
        {
            if (idx >= shuffled.Count)
                break;
            child.gameObject.SetActive(true);
            Button answerBtn = child.GetComponent<Button>();
            TextMeshProUGUI answerContent = answerBtn.GetComponentInChildren<TextMeshProUGUI>();
            answerContent.text = shuffled[idx].content;
            int score = shuffled[idx].score;
            if (shuffled[idx].isCorrect == true)
            {
                answerBtn.onClick.AddListener(() =>
                {
                    PlusScore(score);
                });
            }
            int nextQuestionIdx = currentQuestionIdx + 1;
            answerBtn.onClick.AddListener(() =>
            {
                if (nextQuestionIdx < examData.questions.Count)
                    DisplayQuestion(examData.questions[nextQuestionIdx]);
                else
                    Finish();
            });
            idx++;
        }
        currentQuestionIdx++;
    }

    void ResetAnswer()
    {
        foreach (Transform child in answersContainer)
        {
            child.GetComponent<Button>().onClick.RemoveAllListeners();
            child.gameObject.SetActive(false);
        }
    }

    void PlusScore(int score)
    {
        MinigameManager.Instance.AddScore(score, false);
    }

    void Finish()
    {
        ResetAnswer();
        questionText.text = "";
        MinigameManager.Instance.CompleteGame();

    }
}
