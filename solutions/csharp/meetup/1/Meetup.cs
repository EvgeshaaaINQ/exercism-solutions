using System;

public enum Schedule
{
    Teenth,
    First,
    Second,
    Third,
    Fourth,
    Last
}

public class Meetup
{
    private readonly int month;
    private readonly int year;

    public Meetup(int month, int year)
    {
        this.month = month;
        this.year = year;
    }

    public DateTime Day(DayOfWeek dayOfWeek, Schedule schedule)
    {
        switch (schedule)
        {
            case Schedule.Teenth:
                // Серед днів 13..19 рівно один потрібний день тижня
                return FindFrom(13, dayOfWeek);

            case Schedule.First:
                return FindFrom(1, dayOfWeek);

            case Schedule.Second:
                return FindFrom(8, dayOfWeek);

            case Schedule.Third:
                return FindFrom(15, dayOfWeek);

            case Schedule.Fourth:
                return FindFrom(22, dayOfWeek);

            case Schedule.Last:
            {
                // Йдемо від кінця місяця назад до потрібного дня тижня
                int lastDay = DateTime.DaysInMonth(year, month);
                DateTime date = new DateTime(year, month, lastDay);
                while (date.DayOfWeek != dayOfWeek)
                {
                    date = date.AddDays(-1);
                }
                return date;
            }

            default:
                throw new ArgumentException("Unknown schedule");
        }
    }

    // Перший потрібний день тижня, починаючи з числа startDay (протягом 7 днів)
    private DateTime FindFrom(int startDay, DayOfWeek dayOfWeek)
    {
        DateTime date = new DateTime(year, month, startDay);
        while (date.DayOfWeek != dayOfWeek)
        {
            date = date.AddDays(1);
        }
        return date;
    }
}