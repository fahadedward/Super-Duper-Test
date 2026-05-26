using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class QuestionCard : MonoBehaviour
{
    [Header("UI")]
    [SerializeField]
    private TMP_Text questionText;
    [SerializeField]
    private TMP_Text shootingText;
    [SerializeField]
    private List<AnswerButton> answerButtons;

    private Vector3 targetPosition;

    [Header("Controllers")]
    [SerializeField]
    private GameController gameController;

    private int correctAnswerIndex;

    private float targetPos = 1920f;
    private float speed = 1400f;
    
    void Start()
    {
        transform.localPosition = new Vector3(-targetPos, 0f, 0f);

        targetPosition = new Vector3(0f, 0f, 0f);

        SetupQuestion();
        shootingText.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        // Move towards center and stop when we reach it
        if (transform.localPosition != targetPosition)
        {
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, targetPosition, speed * Time.deltaTime);
        }
    }

    public void Initialize(GameController _gameController)
    {
        gameController = _gameController;
    }

    // Setting up our questions and answers
    private void SetupQuestion()
    {
        Question question = QuestionGenerator.Instance.GenerateMathQuestion();
        questionText.text = question.questionText;
        correctAnswerIndex = Random.Range(0, answerButtons.Count);
        int wrongAnswerIndex = 0;

        for (var i = 0; i < answerButtons.Count; i++)
        {
            if (i == correctAnswerIndex)
            {
                answerButtons[i].Setup(question.correctAnswer.ToString(), true, this);
            }
            else
            {
                answerButtons[i].Setup(question.wrongAnswers[wrongAnswerIndex].ToString(), false, this);
                wrongAnswerIndex++;
            }
        }
    }
    // Checking which answer button was pressed, and whether its correct or false
    public void OnAnswerSelected(AnswerButton answerButton)
    {
        shootingText.gameObject.SetActive(true);
        if (answerButton.isCorrect)
        {
            answerButton.SetColor(Color.green);
            gameController.SetAnsweredCorrectly(true);
            shootingText.text = "GREAT JOB!";
            shootingText.color = Color.green;
        }
        else
        {
            answerButton.SetColor(Color.red);
            gameController.SetAnsweredCorrectly(false);
            shootingText.text = "NICE TRY!";
            shootingText.color = Color.red;
            answerButtons[correctAnswerIndex].SetColor(Color.green);
        }

        for (var i = 0; i < answerButtons.Count; i++) 
        {
            answerButtons[i].DisableButton();
        }

        StartCoroutine(AnimateOut());
    }

    // Animating our question card out
    private IEnumerator AnimateOut()
    {
        yield return new WaitForSeconds(1f);

        targetPosition = new Vector3(targetPos, 0f, 0f);
        yield return new WaitForSeconds(1.5f);

        gameController.SetGameplayState(GameController.GameplayState.SHOOTING);
        gameController.QuestionCardDestroyed();
        Destroy(this.gameObject);
    }
}
