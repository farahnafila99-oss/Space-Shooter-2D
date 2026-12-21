using Space_Shooter_2D.UI;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace Space_Shooter_2D.UI
{
    public partial class MenuFormFarah : Form
    {
        // Declaring Custom UI Components

        private Button btnStart;
        private Button btnInstructions;
        private Button btnLeaderboard;
        private Button btnExit;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel cardPanel;
        public MenuFormFarah()
        {
            InitializeComponentCustom();
        }
        private void InitializeComponentCustom()
        {
            // -------------------------------------------------------------
            // 1. Pengaturan Properti Utama Form
            // -------------------------------------------------------------
            this.Size = new Size(800, 600);
            this.Text = "Space Shooter 2D - Main Menu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(11, 13, 27); // Dark Cyber Space Blue

            // Aktifkan DoubleBuffering untuk mencegah kedipan (flicker) saat rendering  GDI +.DoubleBuffered = true;
            // -------------------------------------------------------------
            // 2. Judul Utama & Subtitle (Cyberpunk / Sci-Fi Typography)
            // -------------------------------------------------------------
            lblTitle = new Label
            {
                Text = "SPACE SHOOTER",
                Font = new Font("Consolas", 32, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 240, 255), // Cyan Neon Glow
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(240, 70)
            };
            lblSubtitle = new Label
            {
                Text = "— ARCADE SPACE COMBAT —",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 255, 255), // Pink/Magenta Neon
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(290, 125)
            };
            // -------------------------------------------------------------
            // 3. Container Card / Glass Panel (Wadah Semi-Transparan)
            // -------------------------------------------------------------
            cardPanel = new Panel

            {
                Size = new Size(340, 320),
                Location = new Point(230, 180),
                BackColor = Color.FromArgb(40, 20, 25, 45) // Translucent Layer
            };
            // -------------------------------------------------------------
            // 4. Inisialisasi Tombol Kustom dengan Efek Hover
            // -------------------------------------------------------------
            btnStart = CreateCustomButton("START GAME", new Point(45, 15),
            Color.FromArgb(0, 240, 255));
            btnInstructions = CreateCustomButton("CONTROLS", new Point(45, 85),
            Color.FromArgb(255, 200, 0));
            btnLeaderboard = CreateCustomButton("LEADERBOARD", new Point(45, 155),
            Color.FromArgb(0, 240, 255));
            btnExit = CreateCustomButton("EXIT GAME", new Point(45, 235),
            Color.FromArgb(255, 0, 127));
            // Menghubungkan Event Handler Klik
            btnStart.Click += BtnStart_Click;
            btnInstructions.Click += BtnInstructions_Click;
            btnLeaderboard.Click += BtnLeaderboard_Click;
            btnExit.Click += BtnExit_Click;
            // Memasukkan Tombol ke dalam Card Panel
            cardPanel.Controls.Add(btnStart);
            cardPanel.Controls.Add(btnInstructions);
            cardPanel.Controls.Add(btnLeaderboard);
            cardPanel.Controls.Add(btnExit);
            // Memasukkan Komponen Utama ke Form
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSubtitle);
            this.Controls.Add(cardPanel);
        }
        // -----------------------------------------------------------------
        // Helper Method: Pembuat Tombol Custom Flat dengan Efek Hover
        // -----------------------------------------------------------------
        private Button CreateCustomButton(string text, Point location, Color
        accentColor)
        {
            Button btn = new Button
            {
                Text = text,
                Location = location,
                Size = new Size(250, 50),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Consolas", 12, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(20, 30, 50),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = accentColor;
            // Event saat kursor mouse masuk ke area tombol (Hover In)
            btn.MouseEnter += (s, e) =>

            {
                btn.BackColor = accentColor;
                btn.ForeColor = Color.Black;
            };
            // Event saat kursor mouse keluar dari area tombol (Hover Out)
            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(20, 30, 50);
                btn.ForeColor = Color.White;
            };
            return btn;
        }
        // -----------------------------------------------------------------
        // Logic Event Handler
        // -----------------------------------------------------------------
        private void BtnStart_Click(object sender, EventArgs e)
        {
            MainGameForm gameForm = new MainGameForm();
            this.Hide();
            gameForm.ShowDialog();
            this.Show(); // Menampilkan kembali menu utama setelah game ditutup
        }
        private void BtnInstructions_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
            "PETUNJUK KONTROL:\n\n" +
            "• [W, A, S, D] / [Panah] : Bergerak\n" +
            "• [Spasi] : Tembak Senjata\n" +
            "• [Esc] : Pause Game\n\n" +
            "Hancurkan semua musuh dan bertahan hiduplah!",
            "Petunjuk Permainan",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
            );
        }
        private void BtnLeaderboard_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Belum ada skor pemain.",
                "Leaderboard",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        // -----------------------------------------------------------------
        // Drawing GDI+: Menggambar Frame Border Neon di Sekeliling Form
        // -----------------------------------------------------------------
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            string bgPath = System.IO.Path.Combine(Application.StartupPath,
            "Assets", "Bg_Space_Shooter_2D.jpg");

            if (System.IO.File.Exists(bgPath))
            {
                using (Image bgImage = Image.FromFile(bgPath))
                {
                    // 1. Gambar latar belakang memenuhi canvas
                    g.DrawImage(bgImage, 0, 0, this.ClientSize.Width,

                    this.ClientSize.Height);
                }
                // 2. Optonal: Tambahkan overlay gelap transparan di atas gambar agar UI teks tetap kontras
                using (Brush darkOverlay = new SolidBrush(Color.FromArgb(120, 11,
                13, 27)))
                {
                    g.FillRectangle(darkOverlay, 0, 0, this.ClientSize.Width,
                    this.ClientSize.Height);
                }
            }
            // 3. Menggambar garis tepi aksen neon Cyan
            using (Pen neonPen = new Pen(Color.FromArgb(0, 240, 255), 3))
            {
                g.DrawRectangle(neonPen, 10, 10, this.ClientSize.Width - 20,
                this.ClientSize.Height - 20);
            }
        }
    }
}