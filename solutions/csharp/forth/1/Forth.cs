using System;
using System.Collections.Generic;

public static class Forth
{
    public static string Evaluate(string[] instructions)
    {
        var stack = new List<int>();
        var words = new Dictionary<string, List<string>>();

        foreach (string line in instructions)
        {
            string[] tokens = line.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < tokens.Length; i++)
            {
                if (tokens[i] == ":")
                {
                    int end = Array.IndexOf(tokens, ";", i);
                    if (end == -1 || end < i + 2)
                    {
                        throw new InvalidOperationException();
                    }

                    string name = tokens[i + 1];
                    var body = new List<string>();
                    for (int j = i + 2; j < end; j++)
                    {
                        body.Add(tokens[j]);
                    }
                    Define(name, body, words);
                    i = end;
                }
                else if (words.TryGetValue(tokens[i], out List<string>? body))
                {
                    foreach (string t in body)
                    {
                        Run(t, stack);
                    }
                }
                else
                {
                    Run(tokens[i], stack);
                }
            }
        }

        return string.Join(" ", stack);
    }

    // Нове слово: тіло одразу "розгортається", тому пізніші
    // перевизначення слів його не ламають
    private static void Define(string name, List<string> body, Dictionary<string, List<string>> words)
    {
        if (int.TryParse(name, out _))
        {
            throw new InvalidOperationException();
        }

        var expanded = new List<string>();
        foreach (string token in body)
        {
            if (words.TryGetValue(token, out List<string>? inner))
            {
                expanded.AddRange(inner);
            }
            else
            {
                expanded.Add(token);
            }
        }
        words[name] = expanded;
    }

    // Виконує одне вбудоване слово або число
    private static void Run(string token, List<int> stack)
    {
        if (int.TryParse(token, out int number))
        {
            stack.Add(number);
            return;
        }

        switch (token)
        {
            case "+":
            case "-":
            case "*":
            case "/":
            {
                Need(stack, 2);
                int b = Pop(stack);
                int a = Pop(stack);
                if (token == "+") stack.Add(a + b);
                else if (token == "-") stack.Add(a - b);
                else if (token == "*") stack.Add(a * b);
                else
                {
                    if (b == 0) throw new DivideByZeroException();
                    stack.Add(a / b);
                }
                break;
            }
            case "dup":
                Need(stack, 1);
                stack.Add(stack[stack.Count - 1]);
                break;
            case "drop":
                Need(stack, 1);
                Pop(stack);
                break;
            case "swap":
            {
                Need(stack, 2);
                int b = Pop(stack);
                int a = Pop(stack);
                stack.Add(b);
                stack.Add(a);
                break;
            }
            case "over":
                Need(stack, 2);
                stack.Add(stack[stack.Count - 2]);
                break;
            default:
                throw new InvalidOperationException();
        }
    }

    private static void Need(List<int> stack, int count)
    {
        if (stack.Count < count)
        {
            throw new InvalidOperationException();
        }
    }

    private static int Pop(List<int> stack)
    {
        int value = stack[stack.Count - 1];
        stack.RemoveAt(stack.Count - 1);
        return value;
    }
}