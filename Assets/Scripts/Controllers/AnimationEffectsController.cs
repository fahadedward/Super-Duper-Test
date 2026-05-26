using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AnimationEffectsController : MonoBehaviour
{
    [Header("Controllers")]
    [SerializeField]
    private ScoreController scoreController;

    [Header("Particles")]
    [SerializeField]
    private ParticleSystem confettiParticleSystem;
    [SerializeField]
    private ParticleSystem fireParticles;

    [Header("Text")]
    [SerializeField]
    private TMP_Text popupText;


    // Popup texts
    string[] popupWords =
    {
      "SWISH!",
      "GREAT!",
      "SUPERB!"
    };

    string[] colors =
    {
        "yellow",
        "blue",
        "green",
        "red",
        "purple"
    };


    // Increaseing score
    public void AddScore() 
    {
        scoreController.SetScore(1 * scoreController.GetStreak());

        if (scoreController.GetStreak() >= 3)
        {
            fireParticles.gameObject.SetActive(true);
        }
        scoreController.SetStreak(1);
        confettiParticleSystem.Play();
        popupText.gameObject.SetActive(true);

        string randomPopupWord = popupWords[Random.Range(0, popupWords.Length)];
        popupText.text = ChangeLetterColors(randomPopupWord);
        SoundEvents.TriggerFunzeeScores();
    }

    // Resetting score
    public void ResetScore()
    {
        scoreController.ResetStreak();
        popupText.gameObject.SetActive(true);
        popupText.text = ChangeLetterColors("Almost!");
        SoundEvents.TriggerFunzeeMisses();
        fireParticles.gameObject.SetActive(false);
    }

    // Changing each letter of the popup words to a color
    private string ChangeLetterColors(string word) 
    {
        string result = "";

        for (int i = 0; i < word.Length; i++) 
        {
            string color = colors[i % colors.Length];
            result += $"<color={color}>{word[i]}</color>";
        }

        return result;
    }
}
