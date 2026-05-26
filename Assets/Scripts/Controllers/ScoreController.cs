using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class ScoreController : MonoBehaviour
{

    private int score = 0;
    private int streak = 1;

    [SerializeField]
    private TMP_Text scoreText;

    // Setting our score
    public void SetScore(int currScore)
    {
        score += currScore;
        UpdateScoreText();
    }

    // Returning our score
    public int GetScore()
    {
        return score;
    }

    // Setting our streak
    public void SetStreak(int currStreak)
    {
        streak += currStreak;
    }

    // Resetting our streak
    public void ResetStreak()
    {
        streak = 1;
    }

    // Returning our streak
    public int GetStreak()
    {
        return streak;
    }

    // Updating our score text
    private void UpdateScoreText() 
    {
        scoreText.text = "Score: " + score.ToString();
    }
}
