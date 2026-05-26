using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundController : MonoBehaviour
{
    [Header("Sources")]
    [SerializeField]
    private AudioSource music;
    [SerializeField]
    private AudioSource soundEffects;

    [Header("Clips")]
    [SerializeField]
    private AudioClip bgMusic;
    [SerializeField]
    private AudioClip funzeeScores;
    [SerializeField]
    private AudioClip funzeeMisses;
    [SerializeField]
    private AudioClip correctAnswer;
    [SerializeField]
    private AudioClip incorrectAnswer;

    void Start()
    {
        music.clip = bgMusic;
        music.Play();
    }
    
    // Subscribing to our different sounds
    private void OnEnable()
    {
        SoundEvents.OnFunzeeScores += PlayFunzeeScores;
        SoundEvents.OnFunzeeMisses += PlayFunzeeMisses;

        SoundEvents.OnCorrectAnswer += PlayCorrectAnswer;
        SoundEvents.OnIncorrectAnswer += PlayIncorrectAnswer;
    }

    // Unsubscribing to our different sounds
    private void OnDisable()
    {
        SoundEvents.OnFunzeeScores -= PlayFunzeeScores;
        SoundEvents.OnFunzeeMisses -= PlayFunzeeMisses;

        SoundEvents.OnCorrectAnswer -= PlayCorrectAnswer;
        SoundEvents.OnIncorrectAnswer -= PlayIncorrectAnswer;
    }

    // Play sounds

    private void PlayFunzeeScores() 
    {
        soundEffects.PlayOneShot(funzeeScores);
    }

    private void PlayFunzeeMisses()
    {
        soundEffects.PlayOneShot(funzeeMisses);
    }

    private void PlayCorrectAnswer()
    {
        soundEffects.PlayOneShot(correctAnswer);
    }

    private void PlayIncorrectAnswer()
    {
        soundEffects.PlayOneShot(incorrectAnswer);
    }
}
