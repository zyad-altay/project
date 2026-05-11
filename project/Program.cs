using System;
using System.Linq;
using System.Collections.Generic;

class StatisticsAndOutliers
{
    static void Main()
    {
        int[] numbers = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };
        int n = numbers.Length;
        Array.Sort(numbers);

        double mean = numbers.Average();
        double median = (n % 2 == 0) ? (numbers[n / 2 - 1] + numbers[n / 2]) / 2.0 : numbers[n / 2];
        var mode = numbers.GroupBy(x => x).OrderByDescending(g => g.Count()).First().Key;
        double variance = numbers.Select(x => Math.Pow(x - mean, 2)).Sum() / n;
        double stdDev = Math.Sqrt(variance);
        int range = numbers.Max() - numbers.Min();
        double P20 = Percentile(numbers, 20);
        double P25 = Percentile(numbers, 25);
        double P50 = Percentile(numbers, 50);
        double P75 = Percentile(numbers, 75);
        double IQR = P75 - P25;

        Console.WriteLine("=== Statistics ===");
        Console.WriteLine($"Mean: {mean}");
        Console.WriteLine($"Mode: {mode}");
        Console.WriteLine($"Median: {median}");
        Console.WriteLine($"Variance: {variance}");
        Console.WriteLine($"Standard Deviation: {stdDev}");
        Console.WriteLine($"Range: {range}");
        Console.WriteLine($"P20: {P20}");
        Console.WriteLine($"Q1 (25th percentile): {P25}");
        Console.WriteLine($"Q2 (Median / 50th percentile): {P50}");
        Console.WriteLine($"Q3 (75th percentile): {P75}");
        Console.WriteLine($"Interquartile Range (IQR): {IQR}\n");

        double lowerBound = P25 - 1.5 * IQR;
        double upperBound = P75 + 1.5 * IQR;

        Console.WriteLine("=== Outlier Detection ===");
        Console.WriteLine($"Lower Bound: {lowerBound}");
        Console.WriteLine($"Upper Bound: {upperBound}\n");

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
        return (upper >= n) ? sortedNumbers[lower] : sortedNumbers[lower] * (1 - weight) + sortedNumbers[upper] * weight;
    }
}