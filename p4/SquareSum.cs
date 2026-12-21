//Square(n) Sum
//Complete the square sum function so that it squares each number passed into it
//and then sums the results together.

using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter numbers separated by spaces: ");
        string[] input = Console.ReadLine().Split(' ');

        int sum = 0;

        foreach (string item in input)
        {
            int num = Convert.ToInt32(item);
            sum += num * num;
        }

        Console.WriteLine("Result: " + sum);
    }
}