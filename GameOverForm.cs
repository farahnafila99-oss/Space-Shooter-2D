using System;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Space_Shooter_2D.Services;

namespace Space_Shooter_2D
{
    public class GameOverForm : Form
    {
        private readonly int score;
        private readonly int level;
        private readonly int difficulty;
        private TextBox nameBox;

        public GameOverForm(int score, int level, int difficulty)
        {
            this.score = score; this.level = level; this.difficulty = difficulty; InitializeForm();
        }

        private void InitializeForm()
        {
            Text = "MISSION COMPLETE"; Size = new Size(520, 510); StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false; BackColor = Color.FromArgb(8, 12, 30);
            Label title = new Label { Text = "GAME OVER", Font = new Font("Arial", 26, FontStyle.Bold), ForeColor = Color.Cyan, AutoSize = true, Location = new Point(155, 25) };
            Label result = new Label { Text = "SCORE  " + score + "     LEVEL  " + level + "     DIFFICULTY  " + difficulty + "/10", Font = new Font("Arial", 10, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(65, 75) };
            Label prompt = new Label { Text = "Masukkan nama untuk menyimpan skor:", ForeColor = Color.White, AutoSize = true, Location = new Point(55, 120) };
            nameBox = new TextBox { Text = "Player", MaxLength = 16, Font = new Font("Arial", 12, FontStyle.Bold), Location = new Point(55, 148), Width = 250 };
            Button saveButton = new Button { Text = "SAVE SCORE", Location = new Point(320, 147), Size = new Size(120, 30), BackColor = Color.FromArgb(0, 130, 170), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            saveButton.Click += SaveButton_Click;
            Label leaderboard = new Label { Text = BuildLeaderboard(), Font = new Font("Consolas", 10), ForeColor = Color.LightGreen, AutoSize = false, Size = new Size(390, 230), Location = new Point(55, 205) };
            Controls.Add(title); Controls.Add(result); Controls.Add(prompt); Controls.Add(nameBox); Controls.Add(saveButton); Controls.Add(leaderboard); AcceptButton = saveButton;
        }

        private string BuildLeaderboard()
        {
            StringBuilder builder = new StringBuilder("TOP 10 LEADERBOARD\r\n\r\n");
            var scores = ScoreManager.GetTopScores(10).ToList();
            if (scores.Count == 0) builder.Append("Belum ada skor tersimpan.");
            else for (int i = 0; i < scores.Count; i++) builder.AppendFormat("{0,2}. {1,-16} {2,6}\r\n", i + 1, scores[i].PlayerName, scores[i].Score);
            return builder.ToString();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            ScoreManager.SaveScore(nameBox.Text, score); MessageBox.Show("Skor berhasil disimpan.", "Leaderboard", MessageBoxButtons.OK, MessageBoxIcon.Information); Close();
        }
    }
}
