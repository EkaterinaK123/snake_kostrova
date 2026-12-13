namespace game_snake
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Панель для отрисовки игрового поля с двойной буферизацией.</summary>
        private BufferedPanel gamePanel;

        /// <summary>Метка текущего счёта.</summary>
        private System.Windows.Forms.Label lblScore;

        /// <summary>Метка названия текущего уровня.</summary>
        private System.Windows.Forms.Label lblLevel;

        /// <summary>Метка активных бонусов.</summary>
        private System.Windows.Forms.Label lblStatus;

        /// <summary>Метка рекорда.</summary>
        private System.Windows.Forms.Label lblHighScore;

        /// <summary>Боковая панель с настройками.</summary>
        private System.Windows.Forms.Panel sidePanel;

        /// <summary>Верхняя панель с заголовком.</summary>
        private System.Windows.Forms.Panel topPanel;

        /// <summary>Оверлей стартового меню.</summary>
        private System.Windows.Forms.Panel menuOverlay;

        /// <summary>Заголовок игры.</summary>
        private System.Windows.Forms.Label lblTitle;

        /// <summary>Подпись к выбору сложности.</summary>
        private System.Windows.Forms.Label lblDiff;

        /// <summary>Выпадающий список сложности.</summary>
        private System.Windows.Forms.ComboBox cmbDifficulty;

        /// <summary>Подпись к выбору уровня.</summary>
        private System.Windows.Forms.Label lblLevelSelect;

        /// <summary>Выпадающий список уровней.</summary>
        private System.Windows.Forms.ComboBox cmbLevel;

        /// <summary>Подпись к регулятору громкости.</summary>
        private System.Windows.Forms.Label lblVolume;

        /// <summary>Регулятор громкости.</summary>
        private System.Windows.Forms.TrackBar trackVolume;

        /// <summary>Панель с правилами и легендой.</summary>
        private System.Windows.Forms.Panel infoPanel;

        /// <summary>Метка с описанием управления.</summary>
        private System.Windows.Forms.Label lblControls;

        /// <summary>Метка с легендой еды.</summary>
        private System.Windows.Forms.Label lblLegend;

        /// <summary>Кнопка старта на боковой панели.</summary>
        private System.Windows.Forms.Button btnStartSide;

        /// <summary>Кнопка рестарта.</summary>
        private System.Windows.Forms.Button btnRestart;

        /// <summary>Кнопка паузы.</summary>
        private System.Windows.Forms.Button btnPause;

        /// <summary>Кнопка старта в меню.</summary>
        private System.Windows.Forms.Button btnStart;

        /// <summary>Кнопка выхода.</summary>
        private System.Windows.Forms.Button btnExit;

        /// <summary>Таймер игрового цикла.</summary>
        private System.Windows.Forms.Timer gameTimer;

        /// <summary>Таймер появления бонусов.</summary>
        private System.Windows.Forms.Timer bonusTimer;

        /// <summary>
        /// Освобождает используемые ресурсы.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Инициализирует компоненты формы.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.gamePanel = new BufferedPanel(); // <-- Используем наш класс для устранения мерцания
            this.lblScore = new System.Windows.Forms.Label();
            this.lblHighScore = new System.Windows.Forms.Label();
            this.lblLevel = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblDiff = new System.Windows.Forms.Label();
            this.cmbDifficulty = new System.Windows.Forms.ComboBox();
            this.lblLevelSelect = new System.Windows.Forms.Label();
            this.cmbLevel = new System.Windows.Forms.ComboBox();
            this.lblVolume = new System.Windows.Forms.Label();
            this.trackVolume = new System.Windows.Forms.TrackBar();
            this.infoPanel = new System.Windows.Forms.Panel();
            this.lblControls = new System.Windows.Forms.Label();
            this.lblLegend = new System.Windows.Forms.Label();
            this.btnStartSide = new System.Windows.Forms.Button();
            this.btnRestart = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.sidePanel = new System.Windows.Forms.Panel();
            this.topPanel = new System.Windows.Forms.Panel();
            this.menuOverlay = new System.Windows.Forms.Panel();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.bonusTimer = new System.Windows.Forms.Timer(this.components);

            // ==================== gamePanel ====================
            this.gamePanel.Location = new System.Drawing.Point(0, 70);
            this.gamePanel.Size = new System.Drawing.Size(100, 100);
            this.gamePanel.BackColor = System.Drawing.Color.FromArgb(15, 18, 25);
            this.gamePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.GamePanel_Paint);

            // ==================== topPanel ====================
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Size = new System.Drawing.Size(1400, 70);
            this.topPanel.BackColor = System.Drawing.Color.FromArgb(25, 28, 40);
            this.topPanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            // ==================== sidePanel ====================
            this.sidePanel.Location = new System.Drawing.Point(1100, 70);
            this.sidePanel.Size = new System.Drawing.Size(320, 780);
            this.sidePanel.BackColor = System.Drawing.Color.FromArgb(22, 25, 35);
            this.sidePanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

            // ==================== menuOverlay ====================
            this.menuOverlay.Location = new System.Drawing.Point(0, 70);
            this.menuOverlay.Size = new System.Drawing.Size(1100, 780);
            this.menuOverlay.BackColor = System.Drawing.Color.FromArgb(230, 15, 18, 25);
            this.menuOverlay.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            // ==================== btnStart ====================
            this.btnStart.Size = new System.Drawing.Size(350, 80);
            this.btnStart.Text = "▶ НАЧАТЬ ИГРУ";
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(0, 180, 100);
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.Click += new System.EventHandler(this.BtnStart_Click);
            this.menuOverlay.Controls.Add(this.btnStart);

            // ==================== lblTitle ====================
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Size = new System.Drawing.Size(400, 45);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(0, 220, 120);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Text = "🐍 ЗМЕЙКА ";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.topPanel.Controls.Add(this.lblTitle);

            // ==================== ЭЛЕМЕНТЫ БОКОВОЙ ПАНЕЛИ ====================
            this.lblScore.Location = new System.Drawing.Point(20, 15);
            this.lblScore.Size = new System.Drawing.Size(280, 30);
            this.lblScore.ForeColor = System.Drawing.Color.White;
            this.lblScore.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblScore.Text = "🎯 Очки: 0";
            this.sidePanel.Controls.Add(this.lblScore);

            this.lblHighScore.Location = new System.Drawing.Point(20, 45);
            this.lblHighScore.Size = new System.Drawing.Size(280, 25);
            this.lblHighScore.ForeColor = System.Drawing.Color.Gold;
            this.lblHighScore.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighScore.Text = "🏆 Рекорд: 0";
            this.sidePanel.Controls.Add(this.lblHighScore);

            this.lblLevel.Location = new System.Drawing.Point(20, 80);
            this.lblLevel.Size = new System.Drawing.Size(280, 30);
            this.lblLevel.ForeColor = System.Drawing.Color.FromArgb(100, 220, 255);
            this.lblLevel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLevel.Text = "Уровень 1";
            this.sidePanel.Controls.Add(this.lblLevel);

            this.lblStatus.Location = new System.Drawing.Point(20, 115);
            this.lblStatus.Size = new System.Drawing.Size(280, 25);
            this.lblStatus.ForeColor = System.Drawing.Color.Yellow;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.sidePanel.Controls.Add(this.lblStatus);

            // --- Сложность ---
            this.lblDiff.Location = new System.Drawing.Point(20, 155);
            this.lblDiff.Size = new System.Drawing.Size(280, 20);
            this.lblDiff.ForeColor = System.Drawing.Color.FromArgb(180, 190, 210);
            this.lblDiff.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDiff.Text = "⚙ Сложность:";
            this.sidePanel.Controls.Add(this.lblDiff);

            this.cmbDifficulty.Location = new System.Drawing.Point(20, 175);
            this.cmbDifficulty.Size = new System.Drawing.Size(280, 25);
            this.cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDifficulty.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbDifficulty.BackColor = System.Drawing.Color.FromArgb(35, 40, 55);
            this.cmbDifficulty.ForeColor = System.Drawing.Color.White;
            this.cmbDifficulty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDifficulty.Items.AddRange(new object[] { "🟢 Легко", "🟡 Средне", "🔴 Сложно" });
            this.cmbDifficulty.SelectedIndex = 1;
            this.cmbDifficulty.SelectedIndexChanged += new System.EventHandler(this.CmbDifficulty_Changed);
            this.sidePanel.Controls.Add(this.cmbDifficulty);

            // --- Уровень ---
            this.lblLevelSelect.Location = new System.Drawing.Point(20, 210);
            this.lblLevelSelect.Size = new System.Drawing.Size(280, 20);
            this.lblLevelSelect.ForeColor = System.Drawing.Color.FromArgb(180, 190, 210);
            this.lblLevelSelect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLevelSelect.Text = "🗺 Выбор уровня:";
            this.sidePanel.Controls.Add(this.lblLevelSelect);

            this.cmbLevel.Location = new System.Drawing.Point(20, 230);
            this.cmbLevel.Size = new System.Drawing.Size(280, 25);
            this.cmbLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLevel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbLevel.BackColor = System.Drawing.Color.FromArgb(35, 40, 55);
            this.cmbLevel.ForeColor = System.Drawing.Color.White;
            this.cmbLevel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbLevel.Items.AddRange(new object[] { "🌍 Уровень 1: Поле", "🏟 Уровень 2: Арена", "🌀 Уровень 3: Лабиринт" });
            this.cmbLevel.SelectedIndex = 0;
            this.cmbLevel.SelectedIndexChanged += new System.EventHandler(this.CmbLevel_Changed);
            this.sidePanel.Controls.Add(this.cmbLevel);

            // --- Громкость ---
            this.lblVolume.Location = new System.Drawing.Point(20, 265);
            this.lblVolume.Size = new System.Drawing.Size(280, 20);
            this.lblVolume.ForeColor = System.Drawing.Color.FromArgb(180, 190, 210);
            this.lblVolume.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblVolume.Text = "🔊 Громкость:";
            this.sidePanel.Controls.Add(this.lblVolume);

            this.trackVolume.Location = new System.Drawing.Point(20, 285);
            this.trackVolume.Size = new System.Drawing.Size(280, 30);
            this.trackVolume.Minimum = 0;
            this.trackVolume.Maximum = 100;
            this.trackVolume.Value = 50;
            this.trackVolume.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackVolume.BackColor = System.Drawing.Color.FromArgb(22, 25, 35);
            this.trackVolume.Scroll += new System.EventHandler(this.TrackVolume_Scroll);
            this.sidePanel.Controls.Add(this.trackVolume);

            // ==================== INFO PANEL (ПРАВИЛА И ЛЕГЕНДА) ====================
            this.infoPanel.Location = new System.Drawing.Point(20, 330);
            this.infoPanel.Size = new System.Drawing.Size(280, 155);
            this.infoPanel.BackColor = System.Drawing.Color.FromArgb(30, 35, 48);
            this.sidePanel.Controls.Add(this.infoPanel);

            this.lblControls.Location = new System.Drawing.Point(10, 10);
            this.lblControls.Size = new System.Drawing.Size(260, 65);
            this.lblControls.ForeColor = System.Drawing.Color.LightGray;
            this.lblControls.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblControls.Text = "УПРАВЛЕНИЕ:\nСтрелки — движение\nR — заново\nP — пауза\nESC — в меню";
            this.infoPanel.Controls.Add(this.lblControls);

            this.lblLegend.Location = new System.Drawing.Point(10, 78);
            this.lblLegend.Size = new System.Drawing.Size(260, 70);
            this.lblLegend.ForeColor = System.Drawing.Color.LightGray;
            this.lblLegend.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLegend.Text = "ЛЕГЕНДА ЕДЫ:\n🔴 Обычная (+10)\n🟡 Золотая — Ускорение (+20)\n⚪ Серебряная — Срезает хвост\n🔵 Голубая — Заморозка\n🟣 Фиолетовая — Призрак";
            this.infoPanel.Controls.Add(this.lblLegend);

            // ==================== КНОПКИ ====================
            this.btnStartSide.Location = new System.Drawing.Point(20, 495);
            this.btnStartSide.Size = new System.Drawing.Size(280, 45);
            this.btnStartSide.Text = "▶ СТАРТ";
            this.btnStartSide.ForeColor = System.Drawing.Color.White;
            this.btnStartSide.BackColor = System.Drawing.Color.FromArgb(0, 150, 90);
            this.btnStartSide.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartSide.FlatAppearance.BorderSize = 0;
            this.btnStartSide.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStartSide.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartSide.Click += new System.EventHandler(this.BtnStartSide_Click);
            this.sidePanel.Controls.Add(this.btnStartSide);

            this.btnRestart.Location = new System.Drawing.Point(20, 550);
            this.btnRestart.Size = new System.Drawing.Size(280, 45);
            this.btnRestart.Text = "🔄 ЗАНОВО (R)";
            this.btnRestart.ForeColor = System.Drawing.Color.White;
            this.btnRestart.BackColor = System.Drawing.Color.FromArgb(50, 130, 90);
            this.btnRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestart.FlatAppearance.BorderSize = 0;
            this.btnRestart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRestart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestart.Click += new System.EventHandler(this.BtnRestart_Click);
            this.sidePanel.Controls.Add(this.btnRestart);

            this.btnPause.Location = new System.Drawing.Point(20, 605);
            this.btnPause.Size = new System.Drawing.Size(280, 45);
            this.btnPause.Text = "⏸ ПАУЗА (P)";
            this.btnPause.ForeColor = System.Drawing.Color.White;
            this.btnPause.BackColor = System.Drawing.Color.FromArgb(70, 90, 150);
            this.btnPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPause.FlatAppearance.BorderSize = 0;
            this.btnPause.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPause.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPause.Click += new System.EventHandler(this.BtnPause_Click);
            this.sidePanel.Controls.Add(this.btnPause);

            this.btnExit.Location = new System.Drawing.Point(20, 660);
            this.btnExit.Size = new System.Drawing.Size(280, 45);
            this.btnExit.Text = "🚪 ВЫХОД";
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(150, 50, 50);
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.Click += new System.EventHandler(this.BtnExit_Click);
            this.sidePanel.Controls.Add(this.btnExit);

            // ==================== MainForm ====================
            this.ClientSize = new System.Drawing.Size(1400, 850);
            this.BackColor = System.Drawing.Color.FromArgb(15, 18, 25);
            this.KeyPreview = true;
            this.Text = "🐍 Змейка";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.MinimumSize = new System.Drawing.Size(1000, 750);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Controls.Add(this.gamePanel);
            this.Controls.Add(this.sidePanel);
            this.Controls.Add(this.topPanel);
            this.Controls.Add(this.menuOverlay);

            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            this.Load += new System.EventHandler(this.MainForm_Load);
        }
    }
}