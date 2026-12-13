using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using snake_game; // Ссылка на библиотеку

namespace game_snake
{
    /// <summary>
    /// Главная форма игры. Управляет интерфейсом, таймерами и связывает движок, рендер и звуки.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly GameEngine _engine = new GameEngine();
        private readonly GameRenderer _renderer = new GameRenderer();
        private readonly SoundManager _sound = new SoundManager();
        private readonly InputHandler _input = new InputHandler();
        private readonly HighScoreTable _highScores = new HighScoreTable();
        private readonly LevelLoader _levelLoader = new LevelLoader();

        private bool _paused;
        private bool _gameStarted;

        /// <summary>
        /// Конструктор формы.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            // Подписка на события движка
            _engine.AteNormal += () => _sound.PlayEat();
            _engine.AteBonus += () => _sound.PlayBonus();
            _engine.EnteredPortal += () => _sound.PlayPortal();
            _engine.GameEnded += OnGameEnded;

            // Настройка таймеров
            gameTimer.Tick += GameTimer_Tick;
            bonusTimer.Interval = 3000;
            bonusTimer.Tick += BonusTimer_Tick;

            // Загрузка звуков и стартового уровня
            _sound.Load();
            LoadLevel(0);
            ShowMenu(true);
        }

        private void MainForm_Load(object sender, EventArgs e) => LayoutGame();
        private void MainForm_Resize(object sender, EventArgs e) => LayoutGame();

        /// <summary>
        /// Пересчитывает раскладку элементов при изменении размера окна.
        /// </summary>
        private void LayoutGame()
        {
            if (WindowState == FormWindowState.Minimized) return;

            int topH = 70;
            int sideW = 320;
            int w = ClientSize.Width;
            int h = ClientSize.Height;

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

            if (_engine.Field.Width > 0 && _engine.Field.Height > 0)
            {
                int cellW = availW / _engine.Field.Width;
                int cellH = availH / _engine.Field.Height;
                _renderer.Cell = Math.Max(4, Math.Min(cellW, cellH));

                int boardW = _renderer.Cell * _engine.Field.Width;
                int boardH = _renderer.Cell * _engine.Field.Height;

                gamePanel.SetBounds((areaW - boardW) / 2, topH + (areaH - boardH) / 2, boardW, boardH);
            }
            gamePanel.Invalidate();
        }

        /// <summary>
        /// Показывает или скрывает стартовое меню.
        /// </summary>
        private void ShowMenu(bool show)
        {
            menuOverlay.Visible = show;
            menuOverlay.BringToFront();
            _gameStarted = !show;

            if (show)
            {
                gameTimer.Stop();
                bonusTimer.Stop();
                _sound.PauseMusic();
            }
        }

        /// <summary>
        /// Запускает игровой цикл и фоновую музыку.
        /// </summary>
        private void StartGameLoop()
        {
            ShowMenu(false);
            gameTimer.Interval = _engine.Speed;
            gameTimer.Start();
            bonusTimer.Start();
            gamePanel.Focus();

            _sound.PlayMusic();
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            LoadLevel(0);
            StartGameLoop();
        }

        private void BtnStartSide_Click(object sender, EventArgs e)
        {
            LoadLevel(cmbLevel.SelectedIndex);
            StartGameLoop();
        }

        private void BtnRestart_Click(object sender, EventArgs e)
        {
            LoadLevel(cmbLevel.SelectedIndex);
            StartGameLoop();
        }

        private void BtnPause_Click(object sender, EventArgs e) => TogglePause();
        private void BtnExit_Click(object sender, EventArgs e) => Close();
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e) => _sound.StopMusic();

        private void CmbDifficulty_Changed(object sender, EventArgs e)
        {
            LoadLevel(cmbLevel.SelectedIndex);
            if (_gameStarted) ShowMenu(true);
            LayoutGame();
        }

        private void CmbLevel_Changed(object sender, EventArgs e)
        {
            LoadLevel(cmbLevel.SelectedIndex);
            if (_gameStarted) ShowMenu(true);
            LayoutGame();
        }

        /// <summary>
        /// Загружает указанный уровень с текущей сложностью.
        /// </summary>
        private void LoadLevel(int levelIndex)
        {
            gameTimer.Stop();
            bonusTimer.Stop();
            _paused = false;
            btnPause.Text = "⏸ ПАУЗА (P)";
            btnPause.BackColor = Color.FromArgb(70, 90, 150);

            _engine.LoadLevel(levelIndex, cmbDifficulty.SelectedIndex);

            lblLevel.Text = _levelLoader.GetName(levelIndex);
            UpdateStatus();
            LayoutGame();
            gamePanel.Invalidate();
        }

        /// <summary>
        /// Тик основного игрового таймера.
        /// </summary>
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (_paused || _engine.IsGameOver || !_gameStarted) return;

            _renderer.Pulse();
            _engine.Tick();
            gameTimer.Interval = _engine.Speed;

            UpdateStatus();
            gamePanel.Invalidate();
        }

        /// <summary>
        /// Тик таймера появления бонусов.
        /// </summary>
        private void BonusTimer_Tick(object sender, EventArgs e)
        {
            if (_paused || _engine.IsGameOver || !_gameStarted) return;
            _engine.SpawnBonus();
            gamePanel.Invalidate();
        }

        /// <summary>
        /// Обработчик окончания игры.
        /// </summary>
        private void OnGameEnded()
        {
            gameTimer.Stop();
            bonusTimer.Stop();
            _sound.StopMusic();
            _sound.PlayCrash();
            _highScores.Add(_engine.Score);
            UpdateStatus();
            gamePanel.Invalidate();
        }

        /// <summary>
        /// Включает или выключает паузу.
        /// </summary>
        private void TogglePause()
        {
            if (_engine.IsGameOver || !_gameStarted) return;
            _paused = !_paused;
            btnPause.Text = _paused ? "▶ ПРОДОЛЖИТЬ (P)" : "⏸ ПАУЗА (P)";
            btnPause.BackColor = _paused ? Color.FromArgb(50, 130, 90) : Color.FromArgb(70, 90, 150);

            if (_paused) _sound.PauseMusic();
            else _sound.PlayMusic();

            gamePanel.Invalidate();
        }

        /// <summary>
        /// Обработчик нажатий клавиш.
        /// </summary>
        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (_input.IsRestart(e.KeyCode)) { BtnRestart_Click(this, EventArgs.Empty); return; }
            if (_input.IsPause(e.KeyCode)) { TogglePause(); return; }
            if (_input.IsMenu(e.KeyCode) && _gameStarted) { ShowMenu(true); return; }
            if (_input.IsStart(e.KeyCode) && !_gameStarted) { BtnStart_Click(this, EventArgs.Empty); return; }

            if (_paused || _engine.IsGameOver || !_gameStarted) return;

            if (_input.TryGetDirection(e.KeyCode, _engine.Snake.Direction, out Point next))
                _engine.Snake.Direction = next;
        }

        /// <summary>
        /// Перехват служебных клавиш (стрелок, паузы и т.д.) до того, как они дойдут до других элементов.
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Up || keyData == Keys.Down || keyData == Keys.Left || keyData == Keys.Right ||
                keyData == Keys.R || keyData == Keys.P || keyData == Keys.Space || keyData == Keys.Escape)
            {
                MainForm_KeyDown(this, new KeyEventArgs(keyData));
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>
        /// Обновляет текстовые метки на боковой панели.
        /// </summary>
        private void UpdateStatus()
        {
            lblScore.Text = "🎯 Очки: " + _engine.Score;
            lblHighScore.Text = "🏆 Рекорд: " + Math.Max(_engine.Score, _highScores.Best);

            var parts = new List<string>();
            if (DateTime.Now < _engine.BoostUntil) parts.Add("⚡ Ускорение");
            if (DateTime.Now < _engine.FreezeUntil) parts.Add("❄ Заморозка");
            if (DateTime.Now < _engine.GhostUntil) parts.Add("👻 Призрак");
            lblStatus.Text = parts.Count > 0 ? string.Join(" • ", parts) : "";
        }

        /// <summary>
        /// Обработчик изменения громкости.
        /// </summary>
        private void TrackVolume_Scroll(object sender, EventArgs e)
        {
            _sound.Volume = trackVolume.Value;
            _sound.Enabled = trackVolume.Value > 0;
        }

        /// <summary>
        /// Вызов отрисовки игрового поля.
        /// </summary>
        private void GamePanel_Paint(object sender, PaintEventArgs e)
        {
            _renderer.Render(e.Graphics, gamePanel, _engine, _paused);
        }
    }

    /// <summary>
    /// Панель с двойной буферизацией для устранения мерцания экрана.
    /// </summary>
    public class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }
    }
}