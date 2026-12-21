
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Space_Shooter_2D.Services
{
    public class ScoreEntry
    {
        public string PlayerName { get; set; }
        public int Score { get; set; }
        public DateTime Date { get; set; }

        public ScoreEntry(string playerName, int score, DateTime date)
        {
            PlayerName = playerName;
            Score = score;
            Date = date;
        }
    }

    public static class ScoreManager
    {
        private static readonly string FolderPath =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "SpaceShooter2D"
            );

        private static readonly string FilePath =
            Path.Combine(FolderPath, "scores.txt");

        // SIMPAN SCORE
        public static void SaveScore(string playerName, int score)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(playerName))
                    playerName = "Player";

                if (score < 0)
                    score = 0;

                Directory.CreateDirectory(FolderPath);

                string encodedName = Convert.ToBase64String(
                    System.Text.Encoding.UTF8.GetBytes(playerName.Trim())
                );

                string data = $"{encodedName}|{score}|{DateTime.Now.Ticks}";

                File.AppendAllText(FilePath, data + Environment.NewLine);
            }
            catch (Exception ex)
            {
                throw new IOException(
                    "Gagal menyimpan score pemain.", ex);
            }
        }

        // AMBIL SEMUA SCORE
        public static List<ScoreEntry> GetAllScores()
        {
            List<ScoreEntry> scores = new List<ScoreEntry>();

            if (!File.Exists(FilePath))
                return scores;

            foreach (string line in File.ReadAllLines(FilePath))
            {
                try
                {
                    string[] parts = line.Split('|');

                    if (parts.Length != 3)
                        continue;

                    string playerName =
                        System.Text.Encoding.UTF8.GetString(
                            Convert.FromBase64String(parts[0])
                        );

                    int score = int.Parse(parts[1]);
                    long ticks = long.Parse(parts[2]);

                    scores.Add(new ScoreEntry(
                        playerName,
                        score,
                        new DateTime(ticks)
                    ));
                }
                catch
                {
                    // Lewati data yang rusak
                }
            }

            return scores;
        }

        // AMBIL TOP 10
        public static List<ScoreEntry> GetTopScores(int limit = 10)
        {
            return GetAllScores()
                .OrderByDescending(s => s.Score)
                .ThenBy(s => s.Date)
                .Take(limit)
                .ToList();
        }

        // HAPUS SEMUA SCORE
        public static void ClearScores()
        {
            if (File.Exists(FilePath))
                File.Delete(FilePath);
        }
    }
}
