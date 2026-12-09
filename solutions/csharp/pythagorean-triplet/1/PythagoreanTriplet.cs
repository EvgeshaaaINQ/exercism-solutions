using System;
using System.Collections.Generic;

public static class PythagoreanTriplet
{
    public static IEnumerable<(int a, int b, int c)> TripletsWithSum(int sum)
    {
        // Якщо a < b < c, то a не може бути більшим за третину суми
        for (int a = 1; a < sum / 3; a++)
        {
            // З a² + b² = c² та c = sum - a - b виходить:
            // b = (sum² - 2·sum·a) / (2·(sum - a))
            long numerator = (long)sum * sum - 2L * sum * a;
            long denominator = 2L * (sum - a);

            // b має бути цілим числом
            if (numerator % denominator != 0)
            {
                continue;
            }

            int b = (int)(numerator / denominator);
            int c = sum - a - b;

            if (a < b && b < c)
            {
                yield return (a, b, c);
            }
        }
    }
}