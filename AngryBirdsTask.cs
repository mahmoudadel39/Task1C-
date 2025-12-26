using System;

public class Calculator
{
    public static double Calculate(string userInput)
    {
        var parts = userInput.Split(' ');

        var initialSum = double.Parse(parts[0]);
        var annualInterestRate = double.Parse(parts[1]);
        var termInMonths = int.Parse(parts[2]);

        var monthlyRate = annualInterestRate / 12 / 100;

        return initialSum * Math.Pow(1 + monthlyRate, termInMonths);
    }
}