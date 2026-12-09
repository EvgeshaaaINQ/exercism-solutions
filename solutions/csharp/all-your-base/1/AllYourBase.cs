using System;
using System.Collections.Generic;

public static class AllYourBase
{
    public static int[] Rebase(int inputBase, int[] inputDigits, int outputBase)
    {
        if (inputBase < 2 || outputBase < 2)
        {
            throw new ArgumentException("Base must be at least 2");
        }

        // Шаг 1: цифри у вхідній системі -> звичайне число
        long value = 0;
        foreach (int digit in inputDigits)
        {
            if (digit < 0 || digit >= inputBase)
            {
                throw new ArgumentException("Invalid digit");
            }
            value = value * inputBase + digit;
        }

        // Нуль (або порожній список) записується однією цифрою 0
        if (value == 0)
        {
            return new int[] { 0 };
        }

        // Шаг 2: число -> цифри у вихідній системі
        var result = new List<int>();
        while (value > 0)
        {
            result.Add((int)(value % outputBase));
            value /= outputBase;
        }

        // Цифри зібрані з кінця, тому розвертаємо
        result.Reverse();
        return result.ToArray();
    }
}