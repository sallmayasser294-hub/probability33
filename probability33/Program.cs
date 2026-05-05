using System;
using System.Linq;

class OutlierDetection
{
    static void Main()
    {
        int[] numbers = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };
        Array.Sort(numbers);

        double Q1 = Percentile(numbers, 25);
        double Q3 = Percentile(numbers, 75);
        double IQR = Q3 - Q1;

        double lowerBound = Q1 - 1.5 * IQR;
        double upperBound = Q3 + 1.5 * IQR;

        Console.WriteLine($"Q1: {Q1}, Q3: {Q3}, IQR: {IQR}");
        Console.WriteLine($"Lower Bound: {lowerBound}, Upper Bound: {upperBound}\n");

        foreach (int num in numbers)
        {
            if (num < lowerBound || num > upperBound)
                Console.WriteLine($"{num} is an Outlier");
            else
                Console.WriteLine($"{num} is NOT an Outlier");
        }
    }

    static double Percentile(int[] sortedNumbers, double percentile)
    {
        int n = sortedNumbers.Length;
        double rank = (percentile / 100) * (n - 1);
        int lower = (int)Math.Floor(rank);
        int upper = (int)Math.Ceiling(rank);
        double weight = rank - lower;

        if (upper >= n) return sortedNumbers[lower];
        return sortedNumbers[lower] * (1 - weight) + sortedNumbers[upper] * weight;
    }
}
