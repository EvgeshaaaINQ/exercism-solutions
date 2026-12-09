using System;
using System.Collections.Generic;
using System.Linq;

public static class Dominoes
{
    public static bool CanChain(IEnumerable<(int, int)> dominoes)
    {
        List<(int, int)> list = dominoes.ToList();

        // Порожній набір вважається правильним ланцюжком
        if (list.Count == 0)
        {
            return true;
        }

        // Ланцюжок замкнений, тому починати можна з будь-якої кістки
        (int, int) first = list[0];
        list.RemoveAt(0);

        return Search(first.Item1, first.Item2, list);
    }

    // start - число на початку ланцюжка, end - число на його кінці
    private static bool Search(int start, int end, List<(int, int)> remaining)
    {
        // Кісток не лишилось: ланцюжок має замкнутися
        if (remaining.Count == 0)
        {
            return start == end;
        }

        for (int i = 0; i < remaining.Count; i++)
        {
            (int, int) domino = remaining[i];
            int next;

            if (domino.Item1 == end)
            {
                next = domino.Item2;
            }
            else if (domino.Item2 == end)
            {
                next = domino.Item1;   // кістку перевертаємо
            }
            else
            {
                continue;              // ця кістка не підходить
            }

            var rest = new List<(int, int)>(remaining);
            rest.RemoveAt(i);

            if (Search(start, next, rest))
            {
                return true;
            }
        }

        return false;
    }
}