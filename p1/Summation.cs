//Summation
//Write a program that finds the summation of every number from 1 to num (both inclusive). The number will always be a positive integer greater than 0. Your function only needs to return the result, what is shown between parentheses in the example below is how you reach that result and it's not part of it, see the sample tests.

using System;

public static class Kata
{
static void Main()
{
    Console.Write("Enter a number: ");
    int num = Convert.ToInt32(Console.ReadLine());

    //Console.WriteLine(summation(num));
    int sum = num * (num + 1) / 2;
    Console.WriteLine("Sum: " + sum);
}

    /*public static int summation(int num)
    {
        int sum = 0;

        for (int i = 1; i <= num; i++)
        {
            sum += i;
        }

        return sum;
    }*/
}