using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestionGenerator : MonoBehaviour
{
    public static QuestionGenerator Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Generating a random math equation
    public Question GenerateMathQuestion()
    {
        int firstNumber = Random.Range(1, 8);
        int secondNumber = Random.Range(1, 8);

        string[] operators = { "+", "-", "x" };
        string operatorSymbol = operators[Random.Range(0, operators.Length)];

        int correctAnswer = CalculateAnswer(firstNumber, secondNumber, operatorSymbol);

        string questionText = "What is " + firstNumber + " " + operatorSymbol + " " + secondNumber + "?";

        int[] wrongAnswers = GenerateWrongAnswers(correctAnswer, 3);

        return new Question(questionText, correctAnswer, wrongAnswers);
    }

    // Calculating our answer based on our random selected operator
    private int CalculateAnswer(int first, int second, string operatorSymbol) 
    {
        switch (operatorSymbol)
        {
            case "+":
                return first + second;
            case "-":
                return first - second;
            case "x":
                return first * second;
            default:
                return first + second;
        }
    }

    // Generating wrong answers to fill the rest of the options
    private int[] GenerateWrongAnswers(int correctAnswer, int count)
    {
        int[] wrongAnswers = new int[count];

        for (int i = 0; i < count; i++)
        {
            int wrongAnswer;
            bool isDuplicate;
            do
            {
                wrongAnswer = correctAnswer + Random.Range(-10, 10);

                // Avoiding duplicate same answer
                isDuplicate = (wrongAnswer == correctAnswer);

                for (int j = 0; j < i; j++)
                {
                    // Avoiding identical incorrect answers
                    if (wrongAnswers[j] == wrongAnswer)
                    {
                        isDuplicate = true;
                        break;
                    }
                }
            }
            while (isDuplicate);

            wrongAnswers[i] = wrongAnswer;
        }

        return wrongAnswers;
    }

}
