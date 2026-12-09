using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class Tournament
{
    private class TeamStats
    {
        public int Wins;
        public int Draws;
        public int Losses;
        public int Played => Wins + Draws + Losses;
        public int Points => Wins * 3 + Draws;
    }

    public static void Tally(Stream inStream, Stream outStream)
    {
        var teams = new Dictionary<string, TeamStats>();

        using (var reader = new StreamReader(inStream, leaveOpen: true))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(';');
                if (parts.Length != 3)
                {
                    continue;
                }

                string first = parts[0];
                string second = parts[1];
                string result = parts[2];

                TeamStats a = GetTeam(teams, first);
                TeamStats b = GetTeam(teams, second);

                // Результат записаний з точки зору першої команди
                if (result == "win")
                {
                    a.Wins++;
                    b.Losses++;
                }
                else if (result == "loss")
                {
                    a.Losses++;
                    b.Wins++;
                }
                else if (result == "draw")
                {
                    a.Draws++;
                    b.Draws++;
                }
            }
        }

        // Спочатку за очками (спадання), при рівності за назвою (алфавіт)
        var sorted = teams
            .OrderByDescending(t => t.Value.Points)
            .ThenBy(t => t.Key, StringComparer.Ordinal)
            .ToList();

        var lines = new List<string>();
        lines.Add(Row("Team", "MP", "W", "D", "L", "P"));
        foreach (var team in sorted)
        {
            TeamStats s = team.Value;
            lines.Add(Row(team.Key, s.Played.ToString(), s.Wins.ToString(),
                s.Draws.ToString(), s.Losses.ToString(), s.Points.ToString()));
        }

        using (var writer = new StreamWriter(outStream, leaveOpen: true))
        {
            writer.Write(string.Join("\n", lines));
            writer.Flush();
        }
    }

    private static TeamStats GetTeam(Dictionary<string, TeamStats> teams, string name)
    {
        if (!teams.TryGetValue(name, out TeamStats? stats))
        {
            stats = new TeamStats();
            teams[name] = stats;
        }
        return stats;
    }

    // Форматує один рядок таблиці
    private static string Row(string name, string mp, string w, string d, string l, string p)
    {
        return $"{name,-30} | {mp,2} | {w,2} | {d,2} | {l,2} | {p,2}";
    }
}