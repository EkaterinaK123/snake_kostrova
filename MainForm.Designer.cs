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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.gamePanel = new game_snake.BufferedPanel();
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
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).BeginInit();
            this.infoPanel.SuspendLayout();
            this.sidePanel.SuspendLayout();
            this.topPanel.SuspendLayout();
            this.menuOverlay.SuspendLayout();
            this.SuspendLayout();
            // 
            // gamePanel
            // 
            this.gamePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(18)))), ((int)(((byte)(25)))));
            this.gamePanel.Location = new System.Drawing.Point(0, 70);
            this.gamePanel.Name = "gamePanel";
            this.gamePanel.Size = new System.Drawing.Size(100, 100);
            this.gamePanel.TabIndex = 0;
            this.gamePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.GamePanel_Paint);
            // 
            // lblScore
            // 
            this.lblScore.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblScore.ForeColor = System.Drawing.Color.White;
            this.lblScore.Location = new System.Drawing.Point(20, 15);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(280, 30);
            this.lblScore.TabIndex = 0;
            this.lblScore.Text = "🎯 Очки: 0";
            // 
            // lblHighScore
            // 
            this.lblHighScore.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHighScore.ForeColor = System.Drawing.Color.Gold;
            this.lblHighScore.Location = new System.Drawing.Point(20, 45);
            this.lblHighScore.Name = "lblHighScore";
            this.lblHighScore.Size = new System.Drawing.Size(280, 25);
            this.lblHighScore.TabIndex = 1;
            this.lblHighScore.Text = "🏆 Рекорд: 0";
            // 
            // lblLevel
            // 
            this.lblLevel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(220)))), ((int)(((byte)(255)))));
            this.lblLevel.Location = new System.Drawing.Point(20, 80);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(280, 30);
            this.lblLevel.TabIndex = 2;
            this.lblLevel.Text = "Уровень 1";
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.Yellow;
            this.lblStatus.Location = new System.Drawing.Point(20, 115);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(280, 25);
            this.lblStatus.TabIndex = 3;
            // 
            // lblDiff
            // 
            this.lblDiff.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDiff.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(190)))), ((int)(((byte)(210)))));
            this.lblDiff.Location = new System.Drawing.Point(20, 155);
            this.lblDiff.Name = "lblDiff";
            this.lblDiff.Size = new System.Drawing.Size(280, 20);
            this.lblDiff.TabIndex = 4;
            this.lblDiff.Text = "⚙ Сложность:";
            // 
            // cmbDifficulty
            // 
            this.cmbDifficulty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(55)))));
            this.cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDifficulty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDifficulty.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbDifficulty.ForeColor = System.Drawing.Color.White;
            this.cmbDifficulty.Items.AddRange(new object[] {
            "🟢 Легко",
            "🟡 Средне",
            "🔴 Сложно"});
            this.cmbDifficulty.Location = new System.Drawing.Point(20, 175);
            this.cmbDifficulty.Name = "cmbDifficulty";
            this.cmbDifficulty.Size = new System.Drawing.Size(280, 23);
            this.cmbDifficulty.TabIndex = 5;
            this.cmbDifficulty.SelectedIndexChanged += new System.EventHandler(this.CmbDifficulty_Changed);
            // 
            // lblLevelSelect
            // 
            this.lblLevelSelect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLevelSelect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(190)))), ((int)(((byte)(210)))));
            this.lblLevelSelect.Location = new System.Drawing.Point(20, 210);
            this.lblLevelSelect.Name = "lblLevelSelect";
            this.lblLevelSelect.Size = new System.Drawing.Size(280, 20);
            this.lblLevelSelect.TabIndex = 6;
            this.lblLevelSelect.Text = "🗺 Выбор уровня:";
            // 
            // cmbLevel
            // 
            this.cmbLevel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(55)))));
            this.cmbLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLevel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbLevel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbLevel.ForeColor = System.Drawing.Color.White;
            this.cmbLevel.Items.AddRange(new object[] {
            "🌍 Уровень 1: Поле",
            "🏟 Уровень 2: Арена",
            "🌀 Уровень 3: Лабиринт"});
            this.cmbLevel.Location = new System.Drawing.Point(20, 230);
            this.cmbLevel.Name = "cmbLevel";
            this.cmbLevel.Size = new System.Drawing.Size(280, 23);
            this.cmbLevel.TabIndex = 7;
            this.cmbLevel.SelectedIndexChanged += new System.EventHandler(this.CmbLevel_Changed);
            // 
            // lblVolume
            // 
            this.lblVolume.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblVolume.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(190)))), ((int)(((byte)(210)))));
            this.lblVolume.Location = new System.Drawing.Point(20, 265);
            this.lblVolume.Name = "lblVolume";
            this.lblVolume.Size = new System.Drawing.Size(280, 20);
            this.lblVolume.TabIndex = 8;
            this.lblVolume.Text = "🔊 Громкость:";
            // 
            // trackVolume
            // 
            this.trackVolume.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(25)))), ((int)(((byte)(35)))));
            this.trackVolume.Location = new System.Drawing.Point(20, 285);
            this.trackVolume.Maximum = 100;
            this.trackVolume.Name = "trackVolume";
            this.trackVolume.Size = new System.Drawing.Size(280, 45);
            this.trackVolume.TabIndex = 9;
            this.trackVolume.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackVolume.Value = 50;
            this.trackVolume.Scroll += new System.EventHandler(this.TrackVolume_Scroll);
            // 
            // infoPanel
            // 
            this.infoPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(35)))), ((int)(((byte)(48)))));
            this.infoPanel.Controls.Add(this.lblControls);
            this.infoPanel.Controls.Add(this.lblLegend);
            this.infoPanel.Location = new System.Drawing.Point(20, 330);
            this.infoPanel.Name = "infoPanel";
            this.infoPanel.Size = new System.Drawing.Size(280, 155);
            this.infoPanel.TabIndex = 10;
            // 
            // lblControls
            // 
            this.lblControls.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblControls.ForeColor = System.Drawing.Color.LightGray;
            this.lblControls.Location = new System.Drawing.Point(10, 10);
            this.lblControls.Name = "lblControls";
            this.lblControls.Size = new System.Drawing.Size(260, 65);
            this.lblControls.TabIndex = 0;
            this.lblControls.Text = "УПРАВЛЕНИЕ:\nСтрелки — движение\nR — заново\nP — пауза\nESC — в меню";
            // 
            // lblLegend
            // 
            this.lblLegend.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLegend.ForeColor = System.Drawing.Color.LightGray;
            this.lblLegend.Location = new System.Drawing.Point(10, 78);
            this.lblLegend.Name = "lblLegend";
            this.lblLegend.Size = new System.Drawing.Size(260, 70);
            this.lblLegend.TabIndex = 1;
            this.lblLegend.Text = "ЛЕГЕНДА ЕДЫ:\n🔴 Обычная (+10)\n🟡 Золотая — Ускорение (+20)\n⚪ Серебряная — Срезает" +
    " хвост\n🔵 Голубая — Заморозка\n🟣 Фиолетовая — Призрак";
            // 
            // btnStartSide
            // 
            this.btnStartSide.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(90)))));
            this.btnStartSide.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartSide.FlatAppearance.BorderSize = 0;
            this.btnStartSide.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartSide.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStartSide.ForeColor = System.Drawing.Color.White;
            this.btnStartSide.Location = new System.Drawing.Point(20, 495);
            this.btnStartSide.Name = "btnStartSide";
            this.btnStartSide.Size = new System.Drawing.Size(280, 45);
            this.btnStartSide.TabIndex = 11;
            this.btnStartSide.Text = "▶ СТАРТ";
            this.btnStartSide.UseVisualStyleBackColor = false;
            this.btnStartSide.Click += new System.EventHandler(this.BtnStartSide_Click);
            // 
            // btnRestart
            // 
            this.btnRestart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(130)))), ((int)(((byte)(90)))));
            this.btnRestart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestart.FlatAppearance.BorderSize = 0;
            this.btnRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRestart.ForeColor = System.Drawing.Color.White;
            this.btnRestart.Location = new System.Drawing.Point(20, 550);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(280, 45);
            this.btnRestart.TabIndex = 12;
            this.btnRestart.Text = "🔄 ЗАНОВО (R)";
            this.btnRestart.UseVisualStyleBackColor = false;
            this.btnRestart.Click += new System.EventHandler(this.BtnRestart_Click);
            // 
            // btnPause
            // 
            this.btnPause.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(90)))), ((int)(((byte)(150)))));
            this.btnPause.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPause.FlatAppearance.BorderSize = 0;
            this.btnPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPause.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPause.ForeColor = System.Drawing.Color.White;
            this.btnPause.Location = new System.Drawing.Point(20, 605);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(280, 45);
            this.btnPause.TabIndex = 13;
            this.btnPause.Text = "⏸ ПАУЗА (P)";
            this.btnPause.UseVisualStyleBackColor = false;
            this.btnPause.Click += new System.EventHandler(this.BtnPause_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(20, 660);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(280, 45);
            this.btnExit.TabIndex = 14;
            this.btnExit.Text = "🚪 ВЫХОД";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(180)))), ((int)(((byte)(100)))));
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(0, 0);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(350, 80);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "▶ НАЧАТЬ ИГРУ";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.BtnStart_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(220)))), ((int)(((byte)(120)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(400, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🐍 ЗМЕЙКА ";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // sidePanel
            // 
            this.sidePanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.sidePanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(25)))), ((int)(((byte)(35)))));
            this.sidePanel.Controls.Add(this.lblScore);
            this.sidePanel.Controls.Add(this.lblHighScore);
            this.sidePanel.Controls.Add(this.lblLevel);
            this.sidePanel.Controls.Add(this.lblStatus);
            this.sidePanel.Controls.Add(this.lblDiff);
            this.sidePanel.Controls.Add(this.cmbDifficulty);
            this.sidePanel.Controls.Add(this.lblLevelSelect);
            this.sidePanel.Controls.Add(this.cmbLevel);
            this.sidePanel.Controls.Add(this.lblVolume);
            this.sidePanel.Controls.Add(this.trackVolume);
            this.sidePanel.Controls.Add(this.infoPanel);
            this.sidePanel.Controls.Add(this.btnStartSide);
            this.sidePanel.Controls.Add(this.btnRestart);
            this.sidePanel.Controls.Add(this.btnPause);
            this.sidePanel.Controls.Add(this.btnExit);
            this.sidePanel.Location = new System.Drawing.Point(1100, 70);
            this.sidePanel.Name = "sidePanel";
            this.sidePanel.Size = new System.Drawing.Size(320, 780);
            this.sidePanel.TabIndex = 1;
            // 
            // topPanel
            // 
            this.topPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.topPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(28)))), ((int)(((byte)(40)))));
            this.topPanel.Controls.Add(this.lblTitle);
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Name = "topPanel";
            this.topPanel.Size = new System.Drawing.Size(1400, 70);
            this.topPanel.TabIndex = 2;
            // 
            // menuOverlay
            // 
            this.menuOverlay.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.menuOverlay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(15)))), ((int)(((byte)(18)))), ((int)(((byte)(25)))));
            this.menuOverlay.Controls.Add(this.btnStart);
            this.menuOverlay.Location = new System.Drawing.Point(0, 70);
            this.menuOverlay.Name = "menuOverlay";
            this.menuOverlay.Size = new System.Drawing.Size(1100, 780);
            this.menuOverlay.TabIndex = 3;
            // 
            // MainForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(18)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(1400, 850);
            this.Controls.Add(this.gamePanel);
            this.Controls.Add(this.sidePanel);
            this.Controls.Add(this.topPanel);
            this.Controls.Add(this.menuOverlay);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1000, 750);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "🐍 Змейка";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.trackVolume)).EndInit();
            this.infoPanel.ResumeLayout(false);
            this.sidePanel.ResumeLayout(false);
            this.sidePanel.PerformLayout();
            this.topPanel.ResumeLayout(false);
            this.menuOverlay.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}