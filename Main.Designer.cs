using snake_game;

namespace snakeK
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // ==================== КОНТРОЛЫ ====================
        private BufferedPanel gamePanel;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Label lblStatus;

        private System.Windows.Forms.Label lblDiff;
        private System.Windows.Forms.ComboBox cmbDifficulty;

        private System.Windows.Forms.Label lblLevelSelect;
        private System.Windows.Forms.ComboBox cmbLevel;

        private System.Windows.Forms.Label lblVolume;
        private System.Windows.Forms.TrackBar trackVolume;

        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Button btnPause;

        // ==================== ИГРОВЫЕ ПОЛЯ ====================
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Timer bonusTimer;

        private System.Collections.Generic.List<System.Drawing.Point> snake { get; set; } = new System.Collections.Generic.List<System.Drawing.Point>();
        private System.Collections.Generic.List<Food> foods { get; set; } = new System.Collections.Generic.List<Food>();
        private System.Collections.Generic.List<System.Drawing.Point> walls { get; set; } = new System.Collections.Generic.List<System.Drawing.Point>();
        private System.Collections.Generic.List<System.Drawing.Point> portals { get; set; } = new System.Collections.Generic.List<System.Drawing.Point>();

        private System.Drawing.Point dir;
        private System.Drawing.Point nextDir;
        private int gridW;
        private int gridH;
        private int cell;
        private int baseSpeed;
        private int speed;
        private double speedFactor;
        private bool wrap;
        private int score;
        private int levelIndex;
        private bool gameOver;
        private bool paused;
        private System.Random rnd;
        private System.DateTime boostUntil;
        private System.DateTime freezeUntil;
        private System.DateTime ghostUntil;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.gamePanel = new BufferedPanel();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblLevel = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblDiff = new System.Windows.Forms.Label();
            this.cmbDifficulty = new System.Windows.Forms.ComboBox();
            this.lblLevelSelect = new System.Windows.Forms.Label();
            this.cmbLevel = new System.Windows.Forms.ComboBox();
            this.lblVolume = new System.Windows.Forms.Label();
            this.trackVolume = new System.Windows.Forms.TrackBar();
            this.btnRestart = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.bonusTimer = new System.Windows.Forms.Timer(this.components);

            // ==================== ИНИЦИАЛИЗАЦИЯ ПОЛЕЙ ====================
            this.dir = new System.Drawing.Point(1, 0);
            this.nextDir = new System.Drawing.Point(1, 0);
            this.gridW = 25;
            this.gridH = 20;
            this.cell = 25;
            this.baseSpeed = 180;
            this.speed = 180;
            this.speedFactor = 0.97;
            this.wrap = false;
            this.score = 0;
            this.levelIndex = 0;
            this.gameOver = false;
            this.paused = false;
            this.rnd = new System.Random();
            this.boostUntil = System.DateTime.MinValue;
            this.freezeUntil = System.DateTime.MinValue;
            this.ghostUntil = System.DateTime.MinValue;

            // ==================== gamePanel ====================
            this.gamePanel.Location = new System.Drawing.Point(10, 10);
            this.gamePanel.Size = new System.Drawing.Size(650, 650);
            this.gamePanel.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.gamePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.GamePanel_Paint);

            // ==================== lblScore ====================
            this.lblScore.Location = new System.Drawing.Point(680, 20);
            this.lblScore.AutoSize = true;
            this.lblScore.ForeColor = System.Drawing.Color.White;
            this.lblScore.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblScore.Text = "Очки: 0";

            // ==================== lblLevel ====================
            this.lblLevel.Location = new System.Drawing.Point(680, 50);
            this.lblLevel.AutoSize = true;
            this.lblLevel.ForeColor = System.Drawing.Color.LightGreen;
            this.lblLevel.Font = new System.Drawing.Font("Arial", 10F);
            this.lblLevel.Text = "Уровень";

            // ==================== lblStatus ====================
            this.lblStatus.Location = new System.Drawing.Point(680, 80);
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.Yellow;
            this.lblStatus.Font = new System.Drawing.Font("Arial", 9F);

            // ==================== lblDiff ====================
            this.lblDiff.Location = new System.Drawing.Point(680, 110);
            this.lblDiff.AutoSize = true;
            this.lblDiff.ForeColor = System.Drawing.Color.White;
            this.lblDiff.Text = "Сложность:";

            // ==================== cmbDifficulty ====================
            this.cmbDifficulty.Location = new System.Drawing.Point(680, 130);
            this.cmbDifficulty.Width = 150;
            this.cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDifficulty.Items.AddRange(new object[] { "Легко", "Средне", "Сложно" });
            this.cmbDifficulty.SelectedIndex = 1;
            this.cmbDifficulty.SelectedIndexChanged += new System.EventHandler(this.CmbDifficulty_Changed);

            // ==================== lblLevelSelect ====================
            this.lblLevelSelect.Location = new System.Drawing.Point(680, 165);
            this.lblLevelSelect.AutoSize = true;
            this.lblLevelSelect.ForeColor = System.Drawing.Color.White;
            this.lblLevelSelect.Text = "Выбор уровня:";

            // ==================== cmbLevel ====================
            this.cmbLevel.Location = new System.Drawing.Point(680, 185);
            this.cmbLevel.Width = 150;
            this.cmbLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLevel.Items.AddRange(new object[] { "Уровень 1: Поле", "Уровень 2: Арена", "Уровень 3: Лабиринт" });
            this.cmbLevel.SelectedIndex = 0;
            this.cmbLevel.SelectedIndexChanged += new System.EventHandler(this.CmbLevel_Changed);

            // ==================== lblVolume ====================
            this.lblVolume.Location = new System.Drawing.Point(680, 220);
            this.lblVolume.AutoSize = true;
            this.lblVolume.ForeColor = System.Drawing.Color.White;
            this.lblVolume.Text = "Громкость:";

            // ==================== trackVolume ====================
            this.trackVolume.Location = new System.Drawing.Point(680, 240);
            this.trackVolume.Width = 150;
            this.trackVolume.Minimum = 0;
            this.trackVolume.Maximum = 100;
            this.trackVolume.Value = 50;
            this.trackVolume.Scroll += new System.EventHandler(this.TrackVolume_Scroll);

            // ==================== btnRestart ====================
            this.btnRestart.Location = new System.Drawing.Point(680, 290);
            this.btnRestart.Width = 150;
            this.btnRestart.Text = "Заново (R)";
            this.btnRestart.ForeColor = System.Drawing.Color.White;
            this.btnRestart.BackColor = System.Drawing.Color.DimGray;
            this.btnRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestart.Click += new System.EventHandler(this.BtnRestart_Click);

            // ==================== btnPause ====================
            this.btnPause.Location = new System.Drawing.Point(680, 325);
            this.btnPause.Width = 150;
            this.btnPause.Text = "Пауза (P)";
            this.btnPause.ForeColor = System.Drawing.Color.White;
            this.btnPause.BackColor = System.Drawing.Color.DimGray;
            this.btnPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPause.Click += new System.EventHandler(this.BtnPause_Click);

            // ==================== MainForm ====================
            this.ClientSize = new System.Drawing.Size(900, 700);
            this.BackColor = System.Drawing.Color.Black;
            this.KeyPreview = true;
            this.Text = "Змейка";

            // ЗАПРЕТ НА ИЗМЕНЕНИЕ РАЗМЕРА ОКНА
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);

            this.Controls.Add(this.gamePanel);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblLevel);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblDiff);
            this.Controls.Add(this.cmbDifficulty);
            this.Controls.Add(this.lblLevelSelect);
            this.Controls.Add(this.cmbLevel);
            this.Controls.Add(this.lblVolume);
            this.Controls.Add(this.trackVolume);
            this.Controls.Add(this.btnRestart);
            this.Controls.Add(this.btnPause);
        }
    }
}