using System.Collections.Generic;
using UnityEngine;

public static class SongResultData
{
    public static int LastScore;
    public static int LastSongIndex;

    public static void SaveScore(int songIndex, int newScore)
    {
        LastScore = newScore;
        LastSongIndex = songIndex;

        List<int> topScores = GetTopScores(songIndex);
        topScores.Add(newScore);
        topScores.Sort((a, b) => b.CompareTo(a));

        for (int i = 0; i < 3; i++)
        {
            int scoreToSave = i < topScores.Count ? topScores[i] : 0;
            PlayerPrefs.SetInt(GetKey(songIndex, i), scoreToSave);
        }

        PlayerPrefs.Save();
    }

    public static List<int> GetTopScores(int songIndex)
    {
        List<int> scores = new List<int>();
        for (int i = 0; i < 3; i++)
        {
            scores.Add(PlayerPrefs.GetInt(GetKey(songIndex, i), 0));
        }
        return scores;
    }

    private static string GetKey(int songIndex, int rank)
    {
        return "Song_" + songIndex + "_Top_" + rank;
    }
}