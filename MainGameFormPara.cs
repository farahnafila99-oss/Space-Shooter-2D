using Space_Shooter_2D.Entities;
using Space_Shooter_2D.UI;
using Space_Shooter_2D.Visuals;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Media; // Untuk memutar audio BGM
using System.Windows.Forms;

namespace Space_Shooter_2D
{
    public partial class MainGameForm : Form
    {
        // 1. Game Loop Engine & Input Handling
        private Timer gameTimer;
        private SoundPlayer bgmPlayer; // Objek pemutar musik latar
        private bool goLeft, goRight, goUp, goDown, isShooting;
        private int shootCooldown = 0;

        // 2. Visual & HUD Systems
        private Starfield starfield;
        private ParticleManager particleManager;
        private HUD hud;

        // 3. Sprite Entity Collections (PBO)
        private PlayerShip player;
        private List<Bullet> bullets = new List<Bullet>();
        private List<EnemyShip> enemies = new List<EnemyShip>();
        private List<Obstacle> obstacles = new List<Obstacle>();
        private List<HealthPickup> healthPickups = new List<HealthPickup>();

        // 4. Game State & Spawner Properties
        private int score = 0;
        private int currentLevel = 1;
        private readonly int difficulty;
        private int spawnTimer = 0;
        private int spawnInterval = 40; // Spawn musuh setiap ~0.66 detik
        private bool isGameOver = false;
        private bool gameOverShown = false;
        private Random rand = new Random();

        public MainGameForm(int difficulty = 1)
        {
            this.difficulty = Math.Max(1, Math.Min(10, difficulty));
            InitializeComponent();

            // Optimasi Double Buffering untuk rendering sprite yang mulus tanpa flicker
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            this.Size = new Size(800, 600);
            this.Text = "Space Shooter 2D - Sprite Based Engine";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            this.Load += new EventHandler(MainGameForm_Load);
            this.KeyDown += new KeyEventHandler(MainGameForm_KeyDown);
            this.KeyUp += new KeyEventHandler(MainGameForm_KeyUp);
            this.Paint += new PaintEventHandler(MainGameForm_Paint);
        }

        private void InitializeComponent()
        {

        }

        private void MainGameForm_Load(object sender, EventArgs e)
        {
            // Memutar musik BGM secara berulang saat game dimulai
            try
            {
                bgmPlayer = new SoundPlayer(@"Audio\bgm.wav");
                bgmPlayer.PlayLooping();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memutar audio: " + ex.Message, "Audio Error");
            }

            // Inisialisasi Player Ship Sprite di Posisi Tengah Bawah
            player = new PlayerShip((this.ClientSize.Width - 48) / 2f, this.ClientSize.Height - 90);

            // Inisialisasi Starfield, ParticleManager, dan HUD
            starfield = new Starfield(this.ClientSize.Width, this.ClientSize.Height, 120);
            particleManager = new ParticleManager();
            hud = new HUD();

            // Inisialisasi Game Loop Engine (60 FPS)
            gameTimer = new Timer();
            gameTimer.Interval = 16;
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();
        }

        // --- GAME LOOP TICK (60 FPS) ---
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (!isGameOver)
            {
                // 1. Update Input Gerak Player
                UpdatePlayerInput();

                // 2. Kontrol Mekanisme Tembakan Peluru Sprite
                HandlePlayerShooting();

                // 3. Spawner Musuh Sprite Otomatis
                HandleEnemySpawning();
                HandleObstacleSpawning();
                HandleHealthPickupSpawning();

                // 4. Update Posisi Seluruh Entitas
                player?.Update();
                UpdateEntities();

                // 5. Engine Deteksi Benturan (Collision Detection)
                CheckCollisions();

                UpdateProgression();

                // 6. Update Starfield & Partikel Ledakan
                starfield?.Update();
                particleManager?.Update();
            }

            // Memicu penggambaran ulang canvas (MainGameForm_Paint)
            this.Invalidate();

            if (isGameOver && !gameOverShown)
            {
                gameOverShown = true;
                bgmPlayer?.Stop(); // Hentikan BGM saat Game Over
                using (GameOverForm gameOver = new GameOverForm(score, currentLevel, difficulty))
                    gameOver.ShowDialog(this);
            }
        }

        private void UpdatePlayerInput()
        {
            float moveX = 0, moveY = 0;
            if (goLeft) moveX -= 1;
            if (goRight) moveX += 1;
            if (goUp) moveY -= 1;
            if (goDown) moveY += 1;

            player.Move(moveX, moveY, this.ClientSize);
        }

        private void HandlePlayerShooting()
        {
            if (shootCooldown > 0) shootCooldown--;

            if (isShooting && shootCooldown <= 0)
            {
                // Posisikan spawn peluru tepat di moncong tengah sprite pesawat pemain
                float bulletX = player.Position.X + (player.Size.Width / 2f) - 2f;
                float bulletY = player.Position.Y - 14f;

                bullets.Add(new Bullet(bulletX, bulletY, -11f, false));
                shootCooldown = 9; // Delay tembakan (~0.15 detik)
            }
        }

        private void HandleEnemySpawning()
        {
            spawnTimer++;
            spawnInterval = Math.Max(12, 44 - (difficulty * 2) - (currentLevel * 2));
            if (spawnTimer >= spawnInterval)
            {
                spawnTimer = 0;
                float spawnX = rand.Next(20, this.ClientSize.Width - 60);
                EnemyShip enemy = new EnemyShip(spawnX, -40);
                enemy.Speed = 1.8f + difficulty * 0.18f + currentLevel * 0.12f;
                enemy.Velocity = new PointF(0, enemy.Speed);
                enemies.Add(enemy);
            }
        }

        private void HandleObstacleSpawning()
        {
            if (rand.Next(0, 1000) < 10 + difficulty)
            {
                float size = rand.Next(28, 58);
                float x = rand.Next(10, Math.Max(11, this.ClientSize.Width - (int)size));
                float speed = 1.4f + difficulty * 0.12f + currentLevel * 0.08f;
                obstacles.Add(new Obstacle(x, -size, size, speed, rand));
            }
        }

        private void HandleHealthPickupSpawning()
        {
            if (rand.Next(0, 1800) < 4)
            {
                float x = rand.Next(20, Math.Max(21, this.ClientSize.Width - 45));
                healthPickups.Add(new HealthPickup(x, -25, 2.2f + currentLevel * 0.08f));
            }
        }

        private void UpdateEntities()
        {
            // Update & bersihkan peluru yang tidak aktif/keluar layar
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                bullets[i].Update();
                if (!bullets[i].IsActive) bullets.RemoveAt(i);
            }

            // Update & bersihkan musuh yang tidak aktif/keluar layar
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                enemies[i].Update();
                if (!enemies[i].IsActive) enemies.RemoveAt(i);
            }

            for (int i = obstacles.Count - 1; i >= 0; i--)
            {
                obstacles[i].Update();
                if (obstacles[i].Position.Y > ClientSize.Height + 80) obstacles.RemoveAt(i);
            }

            for (int i = healthPickups.Count - 1; i >= 0; i--)
            {
                healthPickups[i].Update();
                if (!healthPickups[i].IsActive) healthPickups.RemoveAt(i);
            }
        }

        // --- COLLISION ENGINE (AABB) ---
        private void CheckCollisions()
        {
            // A. Peluru Player vs Musuh
            foreach (var bullet in bullets)
            {
                if (!bullet.IsActive || bullet.IsEnemyBullet) continue;

                foreach (var enemy in enemies)
                {
                    if (!enemy.IsActive) continue;

                    if (bullet.CollidesWith(enemy))
                    {
                        bullet.IsActive = false;
                        enemy.Health -= 10;

                        if (enemy.Health <= 0)
                        {
                            enemy.IsActive = false;
                            score += 100;

                            // Partikel ledakan neon saat sprite musuh hancur
                            PointF explosionPos = new PointF(enemy.Position.X + enemy.Size.Width / 2, enemy.Position.Y + enemy.Size.Height / 2);
                            particleManager?.SpawnExplosion(explosionPos, Color.FromArgb(255, 0, 127), 22);

                            if (rand.Next(0, 100) < 18)
                                healthPickups.Add(new HealthPickup(enemy.Position.X, enemy.Position.Y, 2.3f));
                        }
                        break;
                    }
                }
            }

            foreach (Obstacle obstacle in obstacles)
            {
                if (!obstacle.IsActive || !obstacle.CollidesWith(player)) continue;
                obstacle.IsActive = false;
                player.Health -= 12 + difficulty;
                particleManager?.SpawnExplosion(player.Position, Color.Orange, 14);
            }

            foreach (HealthPickup pickup in healthPickups)
            {
                if (!pickup.IsActive || !pickup.CollidesWith(player)) continue;
                pickup.IsActive = false;
                player.Health = Math.Min(player.MaxHealth, player.Health + pickup.HealAmount);
                score += 25;
                particleManager?.SpawnExplosion(pickup.Position, Color.Lime, 12);
            }

            if (player.Health <= 0)
            {
                player.Health = 0;
                isGameOver = true;
                gameTimer.Stop();
            }

            // B. Sprite Musuh vs Sprite Player
            foreach (var enemy in enemies)
            {
                if (!enemy.IsActive) continue;

                if (enemy.CollidesWith(player))
                {
                    enemy.IsActive = false;
                    player.Health -= 20;

                    // Partikel benturan di lokasi pesawat
                    PointF impactPos = new PointF(player.Position.X + player.Size.Width / 2, player.Position.Y);
                    particleManager?.SpawnExplosion(impactPos, Color.FromArgb(0, 240, 255), 15);

                    if (player.Health <= 0)
                    {
                        player.Health = 0;
                        isGameOver = true;
                    }
                }
            }
        }

        private void UpdateProgression()
        {
            currentLevel = Math.Max(1, 1 + score / 500);
        }

        // --- RENDERING CANVAS (SPRITE & GDI+) ---
        private void MainGameForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Clear Background dengan warna Deep Space
            g.Clear(Color.FromArgb(11, 13, 27));

            // 1. Render Starfield Parallax Background
            starfield?.Draw(g);

            // 2. Render Sprite Peluru
            foreach (var bullet in bullets) bullet.Draw(g);

            // 3. Render Sprite Musuh
            foreach (var enemy in enemies) enemy.Draw(g);

            // 4. Render Sprite Player Ship
            if (!isGameOver) player?.Draw(g);

            // 5. Render Particle System (Ledakan & Percikan)
            particleManager?.Draw(g);

            // 6. Render HUD Overlay di Lapisan Teratas
            foreach (Obstacle obstacle in obstacles) obstacle.Draw(g);
            foreach (HealthPickup pickup in healthPickups) pickup.Draw(g);

            hud?.Draw(g, player != null ? player.Health : 0, player != null ? player.MaxHealth : 100, score, currentLevel, difficulty, isGameOver, this.ClientSize.Width, this.ClientSize.Height);
        }

        // --- KEYBOARD CONTROLLER ---
        private void MainGameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left) goLeft = true;
            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right) goRight = true;
            if (e.KeyCode == Keys.W || e.KeyCode == Keys.Up) goUp = true;
            if (e.KeyCode == Keys.S || e.KeyCode == Keys.Down) goDown = true;
            if (e.KeyCode == Keys.Space) isShooting = true;

            // Restart Engine saat Game Over
            if (e.KeyCode == Keys.R && isGameOver)
            {
                RestartGame();
            }

            if (e.KeyCode == Keys.Escape) this.Close();
        }

        private void MainGameForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left) goLeft = false;
            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right) goRight = false;
            if (e.KeyCode == Keys.W || e.KeyCode == Keys.Up) goUp = false;
            if (e.KeyCode == Keys.S || e.KeyCode == Keys.Down) goDown = false;
            if (e.KeyCode == Keys.Space) isShooting = false;
        }

        private void RestartGame()
        {
            bullets.Clear();
            enemies.Clear();
            obstacles.Clear();
            healthPickups.Clear();
            score = 0;
            currentLevel = 1;
            gameOverShown = false;
            player.Health = player.MaxHealth;
            player.Position = new PointF((this.ClientSize.Width - 48) / 2f, this.ClientSize.Height - 90);
            isGameOver = false;
            bgmPlayer?.PlayLooping(); // Putar ulang BGM saat Restart
            gameTimer.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            bgmPlayer?.Stop();
            bgmPlayer?.Dispose();
            if (gameTimer != null) { gameTimer.Stop(); gameTimer.Dispose(); }
        }
    }
}