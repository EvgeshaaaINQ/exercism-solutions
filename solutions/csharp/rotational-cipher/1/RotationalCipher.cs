using System;

public static class RotationalCipher
{
    public static string Rotate(string text, int shiftKey)
    {
        char[] result = new char[text.Length];

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (c >= 'a' && c <= 'z')
            {
                result[i] = Shift(c, 'a', shiftKey);
            }
            else if (c >= 'A' && c <= 'Z')
            {
                result[i] = Shift(c, 'A', shiftKey);
            }
            else
            {
                result[i] = c;   // не літера: залишаємо без змін
            }
        }

        return new string(result);
    }

    // start - перша літера алфавіту потрібного регістру ('a' або 'A')
    private static char Shift(char c, char start, int shiftKey)
    {
        int position = c - start;                       // номер літери: 0..25
        int newPosition = (position + shiftKey) % 26;   // зсув з поверненням на початок
        return (char)(start + newPosition);
    }
}