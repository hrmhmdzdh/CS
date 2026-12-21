//Square Every Digit
//Welcome. In this kata, you are asked to square every digit of a number and concatenate them.

using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int n = Convert.ToInt32(Console.ReadLine());

        string result = "";

        foreach (char digit in n.ToString())
        {
            int num = digit - '0';
            result += (num * num).ToString();
        }

        Console.WriteLine("Result: " + result);
    }
}