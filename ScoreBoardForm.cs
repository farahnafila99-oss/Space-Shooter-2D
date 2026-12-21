using System;
using System.Drawing;
using System.Windows.Forms;
using Space_Shooter_2D.Services;

namespace Space_Shooter_2D
{
    public class ScoreBoardForm : Form
    {
        private readonly ListView scoreList;

        public ScoreBoardForm()
        {
            Text = "SPACE SHOOTER 2D - HIGH SCORE";
            Size = new Size(620, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(8, 12, 30);

            Label title = new Label
            {
                Text = "HIGH SCORE / LEADERBOARD",
                Font = new Font("Arial", 22, FontStyle.Bold),
                ForeColor = Color.Cyan,
                AutoSize = true,
                Location = new Point(125, 25)
            };

            Label subtitle = new Label
            {
                Text = "TOP 10 PILOTS",
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.LightGray,
                AutoSize = true,
                Location = new Point(260, 68)
            };

            scoreList = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                HeaderStyle = ColumnHeaderStyle.Nonclickable,
                BackColor = Color.FromArgb(15, 35, 65),
                ForeColor = Color.White,
                Font = new Font("Consolas", 11),
                Location = new Point(55, 105),
                Size = new Size(495, 290)
            };
            scoreList.Columns.Add("RANK", 70, HorizontalAlignment.Center);
            scoreList.Columns.Add("PLAYER", 230, HorizontalAlignment.Left);
            scoreList.Columns.Add("SCORE", 120, HorizontalAlignment.Right);
            scoreList.Columns.Add("DATE", 100, HorizontalAlignment.Center);

            Button closeButton = new Button
            {
                Text = "CLOSE",
                Size = new Size(140, 38),
                Location = new Point(235, 420),
                BackColor = Color.FromArgb(0, 130, 170),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            closeButton.Click += (sender, e) => Close();

            Controls.Add(title);
            Controls.Add(subtitle);
            Controls.Add(scoreList);
            Controls.Add(closeButton);
            AcceptButton = closeButton;

            LoadScores();
        }

        private void LoadScores()
        {
            scoreList.Items.Clear();
            var scores = ScoreManager.GetTopScores(10);

            for (int i = 0; i < scores.Count; i++)
            {
                ScoreEntry score = scores[i];
                ListViewItem item = new ListViewItem((i + 1).ToString());
                item.SubItems.Add(score.PlayerName);
                item.SubItems.Add(score.Score.ToString("N0"));
                item.SubItems.Add(score.Date.ToString("dd/MM/yyyy"));
                scoreList.Items.Add(item);
            }

            if (scores.Count == 0)
            {
                ListViewItem emptyItem = new ListViewItem("-");
                emptyItem.SubItems.Add("Belum ada skor tersimpan");
                emptyItem.SubItems.Add("-");
                emptyItem.SubItems.Add("-");
                scoreList.Items.Add(emptyItem);
            }
        }
    }
}
