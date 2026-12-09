using System;
using System.Collections.Generic;

public static class VariableLengthQuantity
{
    public static uint[] Encode(uint[] numbers)
    {
        var result = new List<uint>();

        foreach (uint number in numbers)
        {
            // Беремо число по 7 біт з кінця (молодші розряди першими)
            var bytes = new List<uint>();
            uint value = number;

            bytes.Add(value & 0x7F);
            value >>= 7;

            while (value > 0)
            {
                bytes.Add((value & 0x7F) | 0x80);   // не останній байт: ставимо біт 7
                value >>= 7;
            }

            // Ми збирали з кінця, тому розвертаємо
            bytes.Reverse();
            result.AddRange(bytes);
        }

        return result.ToArray();
    }

    public static uint[] Decode(uint[] bytes)
    {
        var result = new List<uint>();
        uint value = 0;
        bool unfinished = false;   // true, якщо останній байт мав біт 7

        foreach (uint b in bytes)
        {
            // Якщо зсув на 7 біт втратить старші розряди - число завелике для uint
            if (value > (uint.MaxValue >> 7))
            {
                throw new OverflowException();
            }

            value = (value << 7) | (b & 0x7F);

            if ((b & 0x80) == 0)
            {
                // Біт 7 не стоїть: це останній байт числа
                result.Add(value);
                value = 0;
                unfinished = false;
            }
            else
            {
                unfinished = true;
            }
        }

        // Послідовність обірвалась на байті з бітом 7
        if (unfinished)
        {
            throw new InvalidOperationException();
        }

        return result.ToArray();
    }
}