using System;

public class Clock : IEquatable<Clock>
{
    private const int MinutesInDay = 24 * 60;

    // Весь час зберігаємо як кількість хвилин від 00:00 (0..1439)
    private readonly int totalMinutes;

    public Clock(int hours, int minutes)
    {
        totalMinutes = Normalize(hours * 60 + minutes);
    }

    public Clock Add(int minutesToAdd)
    {
        return new Clock(0, totalMinutes + minutesToAdd);
    }

    public Clock Subtract(int minutesToSubtract)
    {
        return new Clock(0, totalMinutes - minutesToSubtract);
    }

    // Приводить будь-яке число хвилин (навіть від'ємне) до діапазону 0..1439
    private static int Normalize(int minutes)
    {
        return ((minutes % MinutesInDay) + MinutesInDay) % MinutesInDay;
    }

    public override string ToString()
    {
        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;
        return $"{hours:00}:{minutes:00}";
    }

    public bool Equals(Clock? other)
    {
        return other != null && totalMinutes == other.totalMinutes;
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Clock);
    }

    public override int GetHashCode()
    {
        return totalMinutes.GetHashCode();
    }
}