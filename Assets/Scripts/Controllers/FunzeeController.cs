using System.Collections;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class FunzeeController : MonoBehaviour
{
    [Header("Controllers")]
    [SerializeField]
    private GameController gameController;

    private SpriteRenderer spriteRenderer;

    [Header("Funzee GameObjects")]
    [SerializeField] 
    private GameObject funzeeStart;
    [SerializeField]
    private GameObject funzeeAnimate;

    [Header("Funzee Sprites")]
    [SerializeField]
    private Sprite startSprite;
    [SerializeField]
    private Sprite[] instructionSprites;
    [SerializeField]
    private Sprite readySprite;
    [SerializeField]
    private Sprite microphoneSprite;

    [Header("Texts")]
    [SerializeField]
    private TMP_Text[] instructionsText;
    [SerializeField]
    private TMP_Text countdownText;

    private Coroutine instructionsCoroutine;
    private Coroutine countdownCoroutine;
    private Coroutine shootingCoroutine;

    [Header("Animator")]
    [SerializeField]
    private Animator funzeeAnimator;

    public enum FunzeeState
    {
        INSTRUCTIONS,
        READY,
        WAITING
    }

    private FunzeeState funzeeState = FunzeeState.INSTRUCTIONS;

    private void Awake()
    {
        if (transform.childCount == 0) return;

        spriteRenderer = transform.GetChild(0).GetComponent<SpriteRenderer>();
    }
    void Start()
    {
        SetFunzeeState(FunzeeState.INSTRUCTIONS);
    }

    // Funzee state manager
    private void SetFunzeeState(FunzeeState state)
    {
        funzeeState = state;
         switch (funzeeState)
         {
             case FunzeeState.INSTRUCTIONS:
                funzeeStart.SetActive(true);

                if (instructionsCoroutine != null)
                {
                    StopCoroutine(instructionsCoroutine);
                }
                instructionsCoroutine = StartCoroutine(FunzeeInstructions());

                break;

             case FunzeeState.READY:
                if (countdownCoroutine != null)
                {
                    StopCoroutine(countdownCoroutine);
                }
                countdownCoroutine = StartCoroutine(Countdown());
                break;

            case FunzeeState.WAITING:
                break;
        }
    }

    // Funzee giving instructions timer
    private IEnumerator FunzeeInstructions()
    {
       
        spriteRenderer.sprite = startSprite;

        yield return new WaitForSeconds(1f);

        for (int i = 0; i < instructionSprites.Length; i++)
        {
            
            spriteRenderer.sprite = instructionSprites[i];

            HideAllInstructions();

            instructionsText[i].gameObject.SetActive(true);

            yield return new WaitForSeconds(3f);
        }

        HideAllInstructions();

        SetFunzeeState(FunzeeState.READY);
    }

    // Countdown before game starts
    private IEnumerator Countdown()
    {
        HideAllInstructions();

        spriteRenderer.sprite = microphoneSprite;
        countdownText.gameObject.SetActive(true);

        for (var i = 3; i > 0; i--) 
        {
            countdownText.text = i.ToString();
            yield return new WaitForSeconds(1f);
        }

        countdownText.text = "Go!";
       
        yield return new WaitForSeconds(1f);

        countdownText.gameObject.SetActive(false);
        funzeeStart.gameObject.SetActive(false);
        funzeeAnimate.gameObject.SetActive(true);

        gameController.SetGameState(GameController.GameState.PLAYING);
        gameController.SetGameplayState(GameController.GameplayState.QUESTION);

        SetFunzeeState(FunzeeState.WAITING);
    }

    // Hiding our instruction game objects
    private void HideAllInstructions()
    {
        foreach (var text in instructionsText)
        {
            text.gameObject.SetActive(false);
        }
    }

    // Playing Funzee shooting animation
    public void StartShooting(bool answeredCorrectly)
    {
        if(shootingCoroutine != null)
        {
            StopCoroutine(shootingCoroutine);
        }
        shootingCoroutine = StartCoroutine(ShootAnimation(answeredCorrectly));
    }

    // Playing correct or incorrect Funzee shooting animation
    private IEnumerator ShootAnimation(bool isCorrect)
    {
        if (isCorrect)
        {
           funzeeAnimator.SetTrigger("Score");
        }
        else 
        {
           funzeeAnimator.SetTrigger("Miss");
        }
        
        yield return new WaitForSeconds(1f);

        gameController.SetGameplayState(GameController.GameplayState.QUESTION);
    }
}
