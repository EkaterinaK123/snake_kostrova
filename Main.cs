using game_snake;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace snakeK
{
    public partial class MainForm : Form
    {
        private int portalPulse = 0;
        private SoundPlayer sndEat;
        private SoundPlayer sndBonus;
        private SoundPlayer sndPortal;
        private SoundPlayer sndCrash;
        private System.Windows.Media.MediaPlayer sndMusic;
        private double currentVolume = 0.5;

        public MainForm()
        {
            InitializeComponent();
            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, gamePanel, new object[] { true });

            InitSounds();
            InitTimers();
            LoadLevel(0);
            ShowMenu(true);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LayoutGame();
        }

        // ==================== LAYOUT ====================
        private void MainForm_Resize(object sender, EventArgs e)
        {
            LayoutGame();
        }

        private void LayoutGame()
        {
            if (this.WindowState == FormWindowState.Minimized) return;

            int topH = 70;
            int sideW = 320; // Ширина боковой панели увеличена под текст
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            topPanel.SetBounds(0, 0, w, topH);
            sidePanel.SetBounds(w - sideW, topH, sideW, h - topH);

            int areaW = w - sideW;
            int areaH = h - topH;

            menuOverlay.SetBounds(0, topH, areaW, areaH);
            btnStart.Left = (areaW - btnStart.Width) / 2;
            btnStart.Top = (areaH - btnStart.Height) / 2;

            int padding = 40;
            int availW = Math.Max(100, areaW - padding);
            int availH = Math.Max(100, areaH - padding);

            if (gridW > 0 && gridH > 0)
            {
                int cellW = availW / gridW;
                int cellH = availH / gridH;
                cell = Math.Max(4, Math.Min(cellW, cellH));

                int boardW = cell * gridW;
                int boardH = cell * gridH;

                gamePanel.SetBounds(
                    (areaW - boardW) / 2,
                    topH + (areaH - boardH) / 2,
                    boardW,
                    boardH
                );
            }
            gamePanel.Invalidate();
        }

        // ==================== ЗВУКИ ====================
        private void InitSounds()
        {
            try
            {
                string path = AppDomain.CurrentDomain.BaseDirectory + "Sound\\";
                if (File.Exists(path + "eat.wav")) sndEat = new SoundPlayer(path + "eat.wav");
                if (File.Exists(path + "ding.wav")) sndBonus = new SoundPlayer(path + "ding.wav");
                if (File.Exists(path + "portal.wav")) sndPortal = new SoundPlayer(path + "portal.wav");
                if (File.Exists(path + "crash.wav")) sndCrash = new SoundPlayer(path + "crash.wav");

                if (File.Exists(path + "music.wav"))
                {
                    sndMusic = new System.Windows.Media.MediaPlayer();
                    sndMusic.Open(new Uri(path + "music.wav"));
                    sndMusic.MediaEnded += (s, e) => { sndMusic.Position = TimeSpan.Zero; sndMusic.Play(); };
                    sndMusic.Volume = currentVolume;
                }
            }
            catch { }
        }

        private void TrackVolume_Scroll(object sender, EventArgs e)
        {
            currentVolume = trackVolume.Value / 100.0;
            if (sndMusic != null) sndMusic.Volume = currentVolume;
        }

        private void InitTimers()
        {
            gameTimer.Tick += GameTimer_Tick;
            bonusTimer.Interval = 3000; 
            bonusTimer.Tick += BonusTimer_Tick;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Up || keyData == Keys.Down || keyData == Keys.Left || keyData == Keys.Right ||
                keyData == Keys.R || keyData == Keys.P || keyData == Keys.Space || keyData == Keys.Escape)
            {
                KeyEventArgs e = new KeyEventArgs(keyData);
                MainForm_KeyDown(this, e);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ==================== МЕНЮ И СТАРТ ====================
        private void ShowMenu(bool show)
        {
            menuOverlay.Visible = show;
            menuOverlay.BringToFront();
            gameStarted = !show;
            if (show) { gameTimer.Stop(); bonusTimer.Stop(); sndMusic?.Pause(); }
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            LoadLevel(levelIndex);
            ShowMenu(false);
            gameTimer.Start();
            bonusTimer.Start();
            if (sndMusic != null) { sndMusic.Volume = currentVolume; sndMusic.Position = TimeSpan.Zero; sndMusic.Play(); }
            gamePanel.Focus();
        }

        private void BtnExit_Click(object sender, EventArgs e) => this.Close();
        private void BtnRestart_Click(object sender, EventArgs e) => LoadLevel(levelIndex);
        private void BtnPause_Click(object sender, EventArgs e) => TogglePause();

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e) => sndMusic?.Close();

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.R) { LoadLevel(levelIndex); return; }
            if (e.KeyCode == Keys.P) { TogglePause(); return; }
            if (e.KeyCode == Keys.Escape && gameStarted) { ShowMenu(true); return; }
            if (e.KeyCode == Keys.Space && !gameStarted) { BtnStart_Click(this, EventArgs.Empty); return; }
            if (paused || gameOver || !gameStarted) return;

            Point nd = dir;
            if (e.KeyCode == Keys.Up) nd = new Point(0, -1);
            else if (e.KeyCode == Keys.Down) nd = new Point(0, 1);
            else if (e.KeyCode == Keys.Left) nd = new Point(-1, 0);
            else if (e.KeyCode == Keys.Right) nd = new Point(1, 0);

            if (nd.X != -dir.X || nd.Y != -dir.Y) nextDir = nd;
        }

        private void TogglePause()
        {
            if (gameOver || !gameStarted) return;
            paused = !paused;
            btnPause.Text = paused ? "▶ ПРОДОЛЖИТЬ (P)" : "⏸ ПАУЗА (P)";
            btnPause.BackColor = paused ? Color.FromArgb(50, 130, 90) : Color.FromArgb(70, 90, 150);
            if (paused) sndMusic?.Pause();
            else if (sndMusic != null) { sndMusic.Position = TimeSpan.Zero; sndMusic.Play(); }
            gamePanel.Invalidate();
        }

        // ==================== УРОВНИ ====================
        private void CmbDifficulty_Changed(object sender, EventArgs e)
        {
            switch (cmbDifficulty.SelectedIndex)
            {
                case 0: baseSpeed = 250; speedFactor = 0.99; gridW = 20; gridH = 15; break;
                case 2: baseSpeed = 120; speedFactor = 0.95; gridW = 30; gridH = 25; break;
                default: baseSpeed = 180; speedFactor = 0.97; gridW = 25; gridH = 20; break;
            }
            LoadLevel(levelIndex);
            LayoutGame();
        }

        private void CmbLevel_Changed(object sender, EventArgs e)
        {
            LoadLevel(cmbLevel.SelectedIndex);
            LayoutGame();
        }

        private void LoadLevel(int idx)
        {
            if (gridW <= 0 || gridH <= 0) { gridW = 25; gridH = 20; }
            levelIndex = idx;
            walls.Clear();
            portals.Clear();

            if (idx == 0) wrap = true;
            else if (idx == 1)
            {
                wrap = false;
                for (int x = 0; x < gridW; x++) { walls.Add(new Point(x, 0)); walls.Add(new Point(x, gridH - 1)); }
                for (int y = 0; y < gridH; y++) { walls.Add(new Point(0, y)); walls.Add(new Point(gridW - 1, y)); }
            }
            else if (idx == 2)
            {
                wrap = false;
                for (int x = 0; x < gridW; x++) { walls.Add(new Point(x, 0)); walls.Add(new Point(x, gridH - 1)); }
                for (int y = 0; y < gridH; y++) { walls.Add(new Point(0, y)); walls.Add(new Point(gridW - 1, y)); }
                for (int x = 3; x < gridW / 2 - 2; x++) walls.Add(new Point(x, 4));
                for (int x = gridW / 2 + 2; x < gridW - 3; x++) walls.Add(new Point(x, gridH - 5));
                for (int y = 4; y < gridH - 5; y++) if (y < gridH / 2 - 2 || y > gridH / 2 + 2) walls.Add(new Point(gridW / 2, y)); 
                portals.Add(new Point(2, 2));
                portals.Add(new Point(gridW - 3, gridH - 3));
            }

            snake.Clear();
            snake.Add(new Point(5, 5));
            snake.Add(new Point(4, 5));
            snake.Add(new Point(3, 5)); 
            dir = new Point(1, 0);
            nextDir = dir;
            score = 0; 
            speed = baseSpeed;
            gameOver = false;
            paused = false;
            btnPause.Text = "⏸ ПАУЗА (P)";
            btnPause.BackColor = Color.FromArgb(70, 90, 150);
            foods.Clear();
            boostUntil = freezeUntil = ghostUntil = DateTime.MinValue;
            portalPulse = 0;

            SpawnFood();
            gameTimer.Interval = speed;

            lblLevel.Text = idx == 0 ? "🌍 Уровень 1: Открытое поле" : idx == 1 ? "🏟 Уровень 2: Замкнутая арена" : "🌀 Уровень 3: Лабиринт + порталы";
            UpdateStatus();
            LayoutGame();
            gamePanel.Invalidate();
        }

        // ==================== ИГРОВОЙ ЦИКЛ ====================
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (paused || gameOver || !gameStarted) return;
            portalPulse = (portalPulse + 1) % 10;

            dir = nextDir;
            Point head = snake[0];
            Point nh = new Point(head.X + dir.X, head.Y + dir.Y);

            nh = HandlePortals(nh);

            if (nh.X < 0 || nh.X >= gridW || nh.Y < 0 || nh.Y >= gridH)
            {
                if (wrap) { nh.X = (nh.X + gridW) % gridW; nh.Y = (nh.Y + gridH) % gridH; }
                else { GameOver(); return; }
            }

            if (walls.Contains(nh)) { GameOver(); return; }
            bool ghost = DateTime.Now < ghostUntil;
            if (!ghost && snake.Contains(nh)) { GameOver(); return; }

            snake.Insert(0, nh);
            Food eaten = foods.FirstOrDefault(f => f.Pos == nh);
            if (eaten != null)
            {
                score += eaten.Score;
                foods.Remove(eaten);
                ApplyBonus(eaten);
                if (eaten.Type == FoodType.Normal)
                {
                    speed = Math.Max(50, (int)(speed * speedFactor));
                    gameTimer.Interval = speed;
                    SpawnFood();
                    if (currentVolume > 0.01 && sndEat != null) sndEat.Play();
                }
            }
            else snake.RemoveAt(snake.Count - 1);

            for (int i = foods.Count - 1; i >= 0; i--)
                if (foods[i].Life > 0 && --foods[i].Life == 0) foods.RemoveAt(i);

            UpdateStatus();
            gamePanel.Invalidate();
        }

        private Point HandlePortals(Point nh)
        {
            for (int i = 0; i < portals.Count; i++)
            {
                if (nh == portals[i])
                {
                    int j = (i % 2 == 0) ? i + 1 : i - 1;
                    if (j >= 0 && j < portals.Count)
                    {
                        nh = portals[j];
                        if (currentVolume > 0.01 && sndPortal != null) sndPortal.Play();
                        else SystemSounds.Asterisk.Play();
                    }
                    break;
                }
            }
            return nh;
        }

        private void ApplyBonus(Food f)
        {
            if (currentVolume > 0.01 && sndBonus != null) sndBonus.Play();
            else SystemSounds.Beep.Play();

            switch (f.Type)
            {
                case FoodType.Golden:
                    boostUntil = DateTime.Now.AddSeconds(5);
                    speed = Math.Max(50, speed - 50);
                    gameTimer.Interval = speed;
                    break;
                case FoodType.Scissors:
                    int n = Math.Min(3, snake.Count - 1);
                    for (int i = 0; i < n; i++) snake.RemoveAt(snake.Count - 1);
                    break;
                case FoodType.Freeze:
                    freezeUntil = DateTime.Now.AddSeconds(5);
                    gameTimer.Interval = baseSpeed * 2;
                    break;
                case FoodType.Ghost:
                    ghostUntil = DateTime.Now.AddSeconds(5);
                    break;
            }
        }

        private void SpawnFood()
        {
            Point p = FreeCell();
            if (p.X >= 0) foods.Add(new Food { Pos = p, Type = FoodType.Normal, Score = 10, Life = -1 });
        }

        private void BonusTimer_Tick(object sender, EventArgs e)
        {
            if (paused || gameOver || !gameStarted) return;
            if (foods.Count(f => f.Type != FoodType.Normal) >= 3) return;

            int r = rnd.Next(4);
            FoodType t = r == 0 ? FoodType.Golden : r == 1 ? FoodType.Scissors : r == 2 ? FoodType.Freeze : FoodType.Ghost;
            Point p = FreeCell();
            if (p.X >= 0) foods.Add(new Food { Pos = p, Type = t, Score = t == FoodType.Golden ? 20 : 10, Life = 60 });
        }

        private Point FreeCell()
        {
            for (int i = 0; i < 2000; i++)
            {
                int minX = (levelIndex == 0) ? 0 : 1;
                int minY = (levelIndex == 0) ? 0 : 1;
                int maxX = (levelIndex == 0) ? gridW : gridW - 1;
                int maxY = (levelIndex == 0) ? gridH : gridH - 1;

                var p = new Point(rnd.Next(minX, maxX), rnd.Next(minY, maxY));
                if (snake.Contains(p) || walls.Contains(p) || portals.Contains(p)) continue;
                if (foods.Any(f => f.Pos == p)) continue;
                return p;
            }
            return new Point(-1, -1);
        }

        private void GameOver()
        {
            gameOver = true;
            gameTimer.Stop();
            bonusTimer.Stop();
            sndMusic?.Pause();
            if (currentVolume > 0.01 && sndCrash != null) sndCrash.Play();
            else SystemSounds.Hand.Play();

            if (score > highScore) highScore = score;
            lblHighScore.Text = "🏆 Рекорд: " + highScore;
            gamePanel.Invalidate();
        }

        private void UpdateStatus()
        {
            lblScore.Text = "🎯 Очки: " + score;
            if (score > highScore) highScore = score;
            lblHighScore.Text = "🏆 Рекорд: " + highScore;

            var s = new List<string>();
            if (DateTime.Now < boostUntil) s.Add("⚡ Ускорение");
            if (DateTime.Now < freezeUntil) s.Add("❄ Заморозка");
            if (DateTime.Now < ghostUntil) s.Add("👻 Призрак");
            lblStatus.Text = s.Count > 0 ? string.Join(" • ", s) : "";
        }

        // ==================== РИСОВАНИЕ ====================
        private void GamePanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (var bgBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                gamePanel.ClientRectangle, Color.FromArgb(18, 22, 32), Color.FromArgb(28, 35, 50), 45f))
                g.FillRectangle(bgBrush, gamePanel.ClientRectangle);

            using (var pen = new Pen(Color.FromArgb(35, 42, 58)))
            {
                for (int x = 0; x <= gridW; x++) g.DrawLine(pen, x * cell, 0, x * cell, gridH * cell);
                for (int y = 0; y <= gridH; y++) g.DrawLine(pen, 0, y * cell, gridW * cell, y * cell);
            }

            foreach (var w in walls)
            {
                var rect = new Rectangle(w.X * cell, w.Y * cell, cell, cell);
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(rect, Color.FromArgb(80, 90, 110), Color.FromArgb(50, 58, 75), 90f))
                    g.FillRectangle(brush, rect);
                using (var pen = new Pen(Color.FromArgb(100, 110, 130), 1))
                    g.DrawRectangle(pen, rect);
            }

            foreach (var p in portals)
            {
                int offset = (portalPulse % 5);
                int size = Math.Max(2, cell - 6 - offset * 2);
                using (var brush = new SolidBrush(Color.FromArgb(180, 0, 200, 255)))
                    g.FillEllipse(brush, p.X * cell + 3 + offset, p.Y * cell + 3 + offset, size, size);
                using (var pen = new Pen(Color.White, 2))
                    g.DrawEllipse(pen, p.X * cell + 3 + offset, p.Y * cell + 3 + offset, size, size);
            }

            foreach (var f in foods)
            {
                Color c = f.Type == FoodType.Normal ? Color.FromArgb(255, 70, 70)
                        : f.Type == FoodType.Golden ? Color.FromArgb(255, 215, 0)
                        : f.Type == FoodType.Scissors ? Color.FromArgb(200, 200, 220)
                        : f.Type == FoodType.Freeze ? Color.FromArgb(80, 220, 255)
                        : Color.FromArgb(180, 100, 255);
                var rect = new Rectangle(f.Pos.X * cell + 3, f.Pos.Y * cell + 3, cell - 6, cell - 6);
                using (var b = new SolidBrush(c)) g.FillEllipse(b, rect);
                using (var pen = new Pen(Color.FromArgb(150, 255, 255, 255), 1.5f)) g.DrawEllipse(pen, rect);
            }

            bool ghost = DateTime.Now < ghostUntil;
            for (int i = 0; i < snake.Count; i++)
            {
                Color c = i == 0 ? Color.FromArgb(80, 255, 120) : ghost ? Color.FromArgb(120, 100, 255, 120) : Color.FromArgb(40, 200, 80);
                var rect = new Rectangle(snake[i].X * cell + 1, snake[i].Y * cell + 1, cell - 2, cell - 2);
                using (var b = new SolidBrush(c)) g.FillRectangle(b, rect);
                if (i == 0) using (var pen = new Pen(Color.White, 2)) g.DrawRectangle(pen, rect);
            }

            if (gameOver && gameStarted)
            {
                using (var overlay = new SolidBrush(Color.FromArgb(160, 0, 0, 0))) g.FillRectangle(overlay, gamePanel.ClientRectangle);
                using (var f = new Font("Segoe UI", 40, FontStyle.Bold))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("GAME OVER", f, Brushes.Red, new RectangleF(0, gamePanel.Height / 2f - 80, gamePanel.Width, 80), sf);
                }
                using (var f = new Font("Segoe UI", 16))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("Нажмите R для рестарта", f, Brushes.White, new RectangleF(0, gamePanel.Height / 2f + 20, gamePanel.Width, 40), sf);
                }
            }
            else if (paused && gameStarted)
            {
                using (var overlay = new SolidBrush(Color.FromArgb(160, 0, 0, 0))) g.FillRectangle(overlay, gamePanel.ClientRectangle);
                using (var f = new Font("Segoe UI", 40, FontStyle.Bold))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("ПАУЗА", f, Brushes.Yellow, new RectangleF(0, gamePanel.Height / 2f - 40, gamePanel.Width, 80), sf);
                }
            }
        }
    }

    public class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }
    }
}