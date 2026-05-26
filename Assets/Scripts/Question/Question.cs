using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Question data class
public class Question 
{
    public string questionText;
    public int[] wrongAnswers;
    public int correctAnswer;

    public Question(string questionText, int correctAnswer, int[] wrongAnswers)
    {
        this.questionText = questionText;
        this.correctAnswer = correctAnswer;
        this.wrongAnswers = wrongAnswers;
    }
}
