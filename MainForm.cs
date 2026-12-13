using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using snake_game; 

namespace game_snake
{
    /// <summary>
    /// Главная форма игры. Управляет интерфейсом, таймерами и связывает движок, рендер и звуки.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>Экземпляр игрового движка, содержащий логику змейки, поля и еды.</summary>
        private readonly GameEngine _engine = new GameEngine();

        /// <summary>Экземпляр рендерера для отрисовки графики на панели.</summary>
        private readonly GameRenderer _renderer = new GameRenderer();

        /// <summary>Менеджер звуков и фоновой музыки.</summary>
        private readonly SoundManager _sound = new SoundManager();

        /// <summary>Обработчик ввода с клавиатуры.</summary>
        private readonly InputHandler _input = new InputHandler();

        /// <summary>Таблица для хранения и отображения рекордов.</summary>
        private readonly HighScoreTable _highScores = new HighScoreTable();

        /// <summary>Загрузчик уровней (лабиринтов, стен и порталов).</summary>
        private readonly LevelLoader _levelLoader = new LevelLoader();

        /// <summary>Флаг, указывающий, находится ли игра на паузе.</summary>
        private bool _paused;

        /// <summary>Флаг, указывающий, запущен ли игровой процесс (скрыто ли меню).</summary>
        private bool _gameStarted;

        /// <summary>
        /// Конструктор формы. Инициализирует компоненты, подписывается на события движка,
        /// настраивает таймеры, загружает звуки и стартовый уровень.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            _engine.AteNormal += () => _sound.PlayEat();
            _engine.AteBonus += () => _sound.PlayBonus();
            _engine.EnteredPortal += () => _sound.PlayPortal();
            _engine.GameEnded += OnGameEnded;

            gameTimer.Tick += GameTimer_Tick;
            bonusTimer.Interval = 3000; 
            bonusTimer.Tick += BonusTimer_Tick;

            _sound.Load();
            LoadLevel(0);
            ShowMenu(true);
        }

        /// <summary>
        /// Обработчик загрузки формы. Выполняет первоначальную раскладку элементов.
        /// </summary>
        private void MainForm_Load(object sender, EventArgs e) => LayoutGame();

        /// <summary>
        /// Обработчик изменения размера окна. Пересчитывает раскладку.
        /// </summary>
        private void MainForm_Resize(object sender, EventArgs e) => LayoutGame();

        /// <summary>
        /// Пересчитывает раскладку элементов (панелей, меню и игрового поля)
        /// в зависимости от текущих размеров окна.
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
        /// <param name="show">true — показать меню и остановить игру, false — скрыть меню.</param>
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
        /// Запускает игровой цикл (таймеры) и фоновую музыку.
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

        /// <summary>
        /// Обработчик кнопки «Начать игру» в главном меню.
        /// Запускает тот уровень, который выбран в выпадающем списке.
        /// </summary>
        private void BtnStart_Click(object sender, EventArgs e)
        {
            int level = cmbLevel.SelectedIndex >= 0 ? cmbLevel.SelectedIndex : 0;
            LoadLevel(level);
            StartGameLoop();
        }

        /// <summary>
        /// Обработчик кнопки «Старт» на боковой панели.
        /// </summary>
        private void BtnStartSide_Click(object sender, EventArgs e)
        {
            int level = cmbLevel.SelectedIndex >= 0 ? cmbLevel.SelectedIndex : 0;
            LoadLevel(level);
            StartGameLoop();
        }

        /// <summary>
        /// Обработчик кнопки «Заново». Перезапускает текущий выбранный уровень.
        /// </summary>
        private void BtnRestart_Click(object sender, EventArgs e)
        {
            int level = cmbLevel.SelectedIndex >= 0 ? cmbLevel.SelectedIndex : 0;
            LoadLevel(level);
            StartGameLoop();
        }

        /// <summary>
        /// Обработчик кнопки «Пауза».
        /// </summary>
        private void BtnPause_Click(object sender, EventArgs e) => TogglePause();

        /// <summary>
        /// Обработчик кнопки «Выход». Закрывает приложение.
        /// </summary>
        private void BtnExit_Click(object sender, EventArgs e) => Close();

        /// <summary>
        /// Обработчик закрытия формы. Останавливает музыку перед выходом.
        /// </summary>
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e) => _sound.StopMusic();

        /// <summary>
        /// Обработчик смены сложности в выпадающем списке.
        /// </summary>
        private void CmbDifficulty_Changed(object sender, EventArgs e)
        {
            int level = cmbLevel.SelectedIndex >= 0 ? cmbLevel.SelectedIndex : 0;
            LoadLevel(level);
            if (_gameStarted) ShowMenu(true);
            LayoutGame();
        }

        /// <summary>
        /// Обработчик смены уровня в выпадающем списке.
        /// </summary>
        private void CmbLevel_Changed(object sender, EventArgs e)
        {
            int level = cmbLevel.SelectedIndex >= 0 ? cmbLevel.SelectedIndex : 0;
            LoadLevel(level);
            if (_gameStarted) ShowMenu(true);
            LayoutGame();
        }

        /// <summary>
        /// Загружает указанный уровень с текущей сложностью.
        /// Обновляет интерфейс и синхронизирует выпадающий список.
        /// </summary>
        /// <param name="levelIndex">Индекс уровня (0, 1 или 2).</param>
        private void LoadLevel(int levelIndex)
        {
            gameTimer.Stop();
            bonusTimer.Stop();
            _paused = false;
            btnPause.Text = "⏸ ПАУЗА (P)";
            btnPause.BackColor = Color.FromArgb(70, 90, 150);

            int difficulty = cmbDifficulty.SelectedIndex >= 0 ? cmbDifficulty.SelectedIndex : 1;

            _engine.LoadLevel(levelIndex, difficulty);

            lblLevel.Text = _levelLoader.GetName(levelIndex);

            if (cmbLevel.SelectedIndex != levelIndex)
            {
                cmbLevel.SelectedIndex = levelIndex;
            }

            UpdateStatus();
            LayoutGame();
            gamePanel.Invalidate();
        }

        /// <summary>
        /// Тик основного игрового таймера. Выполняет шаг игры и перерисовывает поле.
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
        /// Обработчик окончания игры. Останавливает таймеры, музыку и сохраняет рекорд.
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
        /// Включает или выключает паузу. При паузе музыка останавливается.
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
        /// Обработчик нажатий клавиш. Управляет движением, паузой, рестартом и выходом.
        /// </summary>
        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (_input.IsRestart(e.KeyCode)) { BtnRestart_Click(this, EventArgs.Empty); return; }
            if (_input.IsPause(e.KeyCode)) { TogglePause(); return; }
            if (_input.IsMenu(e.KeyCode) && _gameStarted) { ShowMenu(true); return; }
            if (_input.IsStart(e.KeyCode) && !_gameStarted) { BtnStart_Click(this, EventArgs.Empty); return; }

            if (_paused || _engine.IsGameOver || !_gameStarted) return;

            // Изменение направления движения змейки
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
        /// Обновляет текстовые метки на боковой панели (очки, рекорд, активные бонусы).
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
        /// Обработчик изменения громкости. Передает значение в SoundManager.
        /// </summary>
        private void TrackVolume_Scroll(object sender, EventArgs e)
        {
            _sound.Volume = trackVolume.Value;
            _sound.Enabled = trackVolume.Value > 0;
        }

        /// <summary>
        /// Вызов отрисовки игрового поля через рендерер.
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
        /// <summary>
        /// Конструктор панели. Включает стили для плавной отрисовки.
        /// </summary>
        public BufferedPanel()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }
    }
}