using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SoundEvents
{
    public static event Action OnFunzeeScores;

    public static event Action OnFunzeeMisses;

    public static event Action OnCorrectAnswer;

    public static event Action OnIncorrectAnswer;

    public static void TriggerCorrectAnswer() 
    {
        OnCorrectAnswer?.Invoke();
    }

    public static void TriggerIncorrectAnswer()
    {
        OnIncorrectAnswer?.Invoke();
    }

    public static void TriggerFunzeeScores()
    {
        OnFunzeeScores?.Invoke();
    }

    public static void TriggerFunzeeMisses()
    {
        OnFunzeeMisses?.Invoke();
    }
}
