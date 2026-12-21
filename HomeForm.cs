
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using Space_Shooter_2D.Services;

namespace Space_Shooter_2D
{
    public class HomeForm : Form
    {
        private Button btnPlay;
        private Button btnHighScore;
        private Button btnHowToPlay;
        private Button btnExit;
        private ComboBox difficultyBox;
        private Timer animationTimer;
        private List<PointF> menuStars = new List<PointF>();

        private Random random = new Random();

        public HomeForm()
        {
            InitializeHome();
        }

        private void InitializeHome()
        {
            this.Text = "SPACE SHOOTER 2D";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.DoubleBuffered = true;
            this.BackColor = Color.FromArgb(8, 12, 30);

            for (int i = 0; i < 80; i++)
                menuStars.Add(new PointF(random.Next(0, 800), random.Next(0, 600)));
            animationTimer = new Timer { Interval = 35 };
            animationTimer.Tick += (s, e) =>
            {
                for (int i = 0; i < menuStars.Count; i++)
                    menuStars[i] = new PointF(menuStars[i].X, menuStars[i].Y + 1.2f);
                for (int i = 0; i < menuStars.Count; i++)
                    if (menuStars[i].Y > ClientSize.Height) menuStars[i] = new PointF(random.Next(ClientSize.Width), -2);
                Invalidate();
            };
            animationTimer.Start();

            // TITLE
            Label title = new Label();
            title.Text = "SPACE SHOOTER";
            title.Font = new Font("Arial", 30, FontStyle.Bold);
            title.ForeColor = Color.Cyan;
            title.TextAlign = ContentAlignment.MiddleCenter;
            title.Size = new Size(700, 60);
            title.Location = new Point(50, 90);
            title.BackColor = Color.Transparent;

            Label subtitle = new Label();
            subtitle.Text = "2D GALAXY BATTLE";
            subtitle.Font = new Font("Arial", 13, FontStyle.Bold);
            subtitle.ForeColor = Color.White;
            subtitle.TextAlign = ContentAlignment.MiddleCenter;
            subtitle.Size = new Size(700, 30);
            subtitle.Location = new Point(50, 150);

            // PLAY BUTTON
            btnPlay = CreateButton("PLAY GAME", 280, 240);
            btnPlay.Click += BtnPlay_Click;

            Label difficultyLabel = new Label
            {
                Text = "DIFFICULTY",
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(280, 205)
            };
            difficultyBox = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(380, 201),
                Width = 140,
                BackColor = Color.FromArgb(15, 35, 65),
                ForeColor = Color.Cyan
            };
            for (int i = 1; i <= 10; i++) difficultyBox.Items.Add("DIFFICULTY " + i);
            difficultyBox.SelectedIndex = 0;

            // HIGH SCORE BUTTON
            btnHighScore = CreateButton("HIGH SCORE", 280, 305);
            btnHighScore.Click += BtnHighScore_Click;

            // HOW TO PLAY BUTTON
            btnHowToPlay = CreateButton("LEADERBOARD", 280, 370);
            btnHowToPlay.Click += BtnHowToPlay_Click;

            // EXIT BUTTON
            btnExit = CreateButton("EXIT", 280, 435);
            btnExit.Click += (s, e) => this.Close();

            Label footer = new Label();
            footer.Text = "© 2026 SPACE SHOOTER 2D";
            footer.Font = new Font("Arial", 9);
            footer.ForeColor = Color.Gray;
            footer.TextAlign = ContentAlignment.MiddleCenter;
            footer.Size = new Size(700, 30);
            footer.Location = new Point(50, 510);

            this.Controls.Add(title);
            this.Controls.Add(subtitle);
            this.Controls.Add(btnPlay);
            this.Controls.Add(difficultyLabel);
            this.Controls.Add(difficultyBox);
            this.Controls.Add(btnHighScore);
            this.Controls.Add(btnHowToPlay);
            this.Controls.Add(btnExit);
            this.Controls.Add(footer);

            this.Paint += HomeForm_Paint;
        }

        private Button CreateButton(string text, int x, int y)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Size = new Size(240, 48);
            btn.Location = new Point(x, y);

            btn.BackColor = Color.FromArgb(15, 35, 65);
            btn.ForeColor = Color.Cyan;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.Cyan;
            btn.FlatAppearance.BorderSize = 2;

            btn.Font = new Font("Arial", 11, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(0, 130, 170);
                btn.ForeColor = Color.White;
            };

            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(15, 35, 65);
                btn.ForeColor = Color.Cyan;
            };

            return btn;
        }

        // BACKGROUND STARS
        private void HomeForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.Clear(Color.FromArgb(8, 12, 30));

            for (int i = 0; i < menuStars.Count; i++)
            {
                float x = menuStars[i].X;
                float y = menuStars[i].Y;
                int size = 2;

                using (SolidBrush brush = new SolidBrush(
                    Color.FromArgb(180, 150, 220, 255)))
                {
                    g.FillEllipse(brush, x, y, size, size);
                }
            }
        }

        // PLAY GAME
        private void BtnPlay_Click(object sender, EventArgs e)
        {
            this.Hide();

            int difficulty = difficultyBox == null ? 1 : difficultyBox.SelectedIndex + 1;
            using (MainGameForm game = new MainGameForm(difficulty))
            {
                game.ShowDialog();
            }

            this.Show();
            this.Activate();
        }

        // HIGH SCORE
        private void BtnHighScore_Click(object sender, EventArgs e)
        {
            using (ScoreBoardForm scoreBoard = new ScoreBoardForm())
                scoreBoard.ShowDialog(this);
        }

        // HOW TO PLAY
        private void BtnHowToPlay_Click(object sender, EventArgs e)
        {
            using (ScoreBoardForm scoreBoard = new ScoreBoardForm())
                scoreBoard.ShowDialog(this);
        }
    }
}
