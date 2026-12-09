using System;
using System.Collections.Generic;

public static class House
{
    // Предмети куплета: індекс 0 - будинок, далі кожен наступний "приєднується" до попереднього
    private static readonly string[] Items =
    {
        "the house that Jack built.",
        "the malt",
        "the rat",
        "the cat",
        "the dog",
        "the cow with the crumpled horn",
        "the maiden all forlorn",
        "the man all tattered and torn",
        "the priest all shaven and shorn",
        "the rooster that crowed in the morn",
        "the farmer sowing his corn",
        "the horse and the hound and the horn"
    };

    // Actions[i] - що робить предмет i з предметом i - 1
    private static readonly string[] Actions =
    {
        "",
        "that lay in",
        "that ate",
        "that killed",
        "that worried",
        "that tossed",
        "that milked",
        "that kissed",
        "that married",
        "that woke",
        "that kept",
        "that belonged to"
    };

    public static string Recite(int verseNumber)
    {
        string verse = "This is " + Items[verseNumber - 1];

        // Йдемо від найновішого предмета до будинку, дописуючи "that ... the ..."
        for (int i = verseNumber - 1; i >= 1; i--)
        {
            verse += " " + Actions[i] + " " + Items[i - 1];
        }

        return verse;
    }

    public static string Recite(int startVerse, int endVerse)
    {
        var verses = new List<string>();
        for (int i = startVerse; i <= endVerse; i++)
        {
            verses.Add(Recite(i));
        }
        return string.Join("\n", verses);
    }
}