using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AnswerButton : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text answerText;

    private Image buttonImage;

    private QuestionCard questionCard;

    public bool isCorrect;

    void Awake() 
    {
        buttonImage = GetComponent<Image>();
    }

    // Setting up our question card
    public void Setup(string text, bool correct, QuestionCard card)
    {
        answerText.text = text;
        isCorrect = correct;
        questionCard = card;

        button.onClick.AddListener(OnClicked);

    }

    // Selecting an answer
    private void OnClicked() 
    {
        questionCard.OnAnswerSelected(this);
    }
    // Setting the color of our button
    public void SetColor(Color color)
    {
        buttonImage = GetComponent<Image>();

        buttonImage.color = color;
    }
    
    // Disabling button after selection
    public void DisableButton() 
    {
        button.enabled = false;
    }

    // Cleanup
    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(OnClicked);
        }
    }

}