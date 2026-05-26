using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [Header("Controllers")]
    [SerializeField]
    private FunzeeController funzeeController;

    [Header("Canvas")]
    [SerializeField] private Transform canvasTransform;

    [Header("Buttons")]
    [SerializeField] private Button playButton;

    [Header("GameObjects")]
    [SerializeField] private GameObject gameLogo;
    [SerializeField] private GameObject funzee;
    [SerializeField] private GameObject questionCard;

    private bool answeredCorrectly = false;

    private QuestionCard currentQuestionCard;

    // Return answered correctly
    public bool GetAnsweredCorrectly()
    {
        return answeredCorrectly;
    }

    // Set our answered correctly bool
    public void SetAnsweredCorrectly(bool answered)
    {
        answeredCorrectly = answered;

        if (answered)
        {
            SoundEvents.TriggerCorrectAnswer();
        }
        else 
        {
            SoundEvents.TriggerIncorrectAnswer();
        }
    }
    public enum GameState 
    {
        START,
        HTP,
        PLAYING
    }

    public enum GameplayState 
    {
        IDLE,
        QUESTION,
        SHOOTING
    }


    private GameState gameState = GameState.START;

    private GameplayState gameplayState = GameplayState.IDLE;

    // Return gameplay state
    public GameplayState GetGameplayState() 
    {
        return gameplayState;
    }

    // Game state manager
    public void SetGameState(GameState state) 
    {
        gameState = state;
        switch (gameState) 
        {
            case GameState.START:
                funzee.gameObject.SetActive(false);
                break;
            case GameState.HTP:
                playButton.gameObject.SetActive(false);
                gameLogo.SetActive(false);
                funzee.SetActive(true);
                break;
            case GameState.PLAYING:
                break;
        }
    }

    // Gameplay state manager
    public void SetGameplayState(GameplayState state)
    {
        gameplayState = state;
        switch (gameplayState)
        {
            case GameplayState.QUESTION:

                if (currentQuestionCard != null) return;

                GameObject spawnedCard = Instantiate(questionCard, canvasTransform);
                currentQuestionCard = spawnedCard.GetComponent<QuestionCard>();
                currentQuestionCard.Initialize(this);
                break;
            case GameplayState.SHOOTING:
                funzeeController.StartShooting(answeredCorrectly);
                break;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        SetGameState(GameState.START);    
    }
    
    // Play button on click
    public void StartGame() 
    {
        SetGameState(GameState.HTP);
    }

    // Reset question card
    public void QuestionCardDestroyed() 
    {
        currentQuestionCard = null;
    }
}
