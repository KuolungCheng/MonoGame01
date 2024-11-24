namespace Group16_Lu_Cheng_QGame
{
    partial class ControlPanelForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel = new TableLayoutPanel();
            lblControlPanel = new Label();
            btnDesign = new Button();
            btnPlay = new Button();
            btnExit = new Button();
            lblQGame = new Label();
            tableLayoutPanel.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel
            // 
            tableLayoutPanel.BackColor = Color.FromArgb(40, 40, 40);
            tableLayoutPanel.ColumnCount = 6;
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel.Controls.Add(lblControlPanel, 0, 0);
            tableLayoutPanel.Controls.Add(btnDesign, 0, 4);
            tableLayoutPanel.Controls.Add(btnPlay, 2, 4);
            tableLayoutPanel.Controls.Add(btnExit, 4, 4);
            tableLayoutPanel.Controls.Add(lblQGame, 1, 1);
            tableLayoutPanel.Dock = DockStyle.Fill;
            tableLayoutPanel.Location = new Point(0, 0);
            tableLayoutPanel.Margin = new Padding(4, 3, 4, 3);
            tableLayoutPanel.Name = "tableLayoutPanel";
            tableLayoutPanel.RowCount = 5;
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel.Size = new Size(1780, 855);
            tableLayoutPanel.TabIndex = 0;
            // 
            // lblControlPanel
            // 
            lblControlPanel.BackColor = Color.FromArgb(50, 50, 50);
            tableLayoutPanel.SetColumnSpan(lblControlPanel, 6);
            lblControlPanel.Dock = DockStyle.Top;
            lblControlPanel.Font = new Font("Bahnschrift", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblControlPanel.ForeColor = Color.White;
            lblControlPanel.Location = new Point(4, 0);
            lblControlPanel.Margin = new Padding(4, 0, 4, 0);
            lblControlPanel.Name = "lblControlPanel";
            lblControlPanel.Padding = new Padding(26, 0, 0, 0);
            lblControlPanel.Size = new Size(1772, 169);
            lblControlPanel.TabIndex = 0;
            lblControlPanel.Text = "Control Panel";
            lblControlPanel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnDesign
            // 
            btnDesign.BackColor = Color.FromArgb(52, 152, 219);
            tableLayoutPanel.SetColumnSpan(btnDesign, 2);
            btnDesign.Dock = DockStyle.Bottom;
            btnDesign.FlatAppearance.BorderSize = 0;
            btnDesign.FlatStyle = FlatStyle.Flat;
            btnDesign.Font = new Font("Bahnschrift", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDesign.ForeColor = Color.White;
            btnDesign.Image = Properties.Resources.Design;
            btnDesign.ImageAlign = ContentAlignment.MiddleLeft;
            btnDesign.Location = new Point(4, 687);
            btnDesign.Margin = new Padding(4, 3, 4, 3);
            btnDesign.Name = "btnDesign";
            btnDesign.Size = new Size(584, 165);
            btnDesign.TabIndex = 1;
            btnDesign.Text = "Design";
            btnDesign.UseVisualStyleBackColor = false;
            btnDesign.Click += btnDesign_Click;
            // 
            // btnPlay
            // 
            btnPlay.BackColor = Color.FromArgb(46, 204, 113);
            tableLayoutPanel.SetColumnSpan(btnPlay, 2);
            btnPlay.Dock = DockStyle.Bottom;
            btnPlay.FlatAppearance.BorderSize = 0;
            btnPlay.FlatStyle = FlatStyle.Flat;
            btnPlay.Font = new Font("Bahnschrift", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPlay.ForeColor = Color.White;
            btnPlay.Image = Properties.Resources.Play;
            btnPlay.ImageAlign = ContentAlignment.MiddleLeft;
            btnPlay.Location = new Point(596, 687);
            btnPlay.Margin = new Padding(4, 3, 4, 3);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(584, 165);
            btnPlay.TabIndex = 2;
            btnPlay.Text = "Play";
            btnPlay.UseVisualStyleBackColor = false;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(231, 76, 60);
            tableLayoutPanel.SetColumnSpan(btnExit, 2);
            btnExit.Dock = DockStyle.Bottom;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Bahnschrift", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.White;
            btnExit.Image = Properties.Resources.ExitGame;
            btnExit.ImageAlign = ContentAlignment.MiddleLeft;
            btnExit.Location = new Point(1188, 687);
            btnExit.Margin = new Padding(4, 3, 4, 3);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(588, 165);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // lblQGame
            // 
            tableLayoutPanel.SetColumnSpan(lblQGame, 4);
            lblQGame.Dock = DockStyle.Fill;
            lblQGame.Font = new Font("Showcard Gothic", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQGame.ForeColor = Color.FromArgb(252, 182, 12);
            lblQGame.Location = new Point(300, 171);
            lblQGame.Margin = new Padding(4, 0, 4, 0);
            lblQGame.Name = "lblQGame";
            tableLayoutPanel.SetRowSpan(lblQGame, 2);
            lblQGame.Size = new Size(1176, 342);
            lblQGame.TabIndex = 4;
            lblQGame.Text = "QGame";
            lblQGame.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ControlPanelForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 224, 224);
            ClientSize = new Size(1780, 855);
            Controls.Add(tableLayoutPanel);
            ForeColor = SystemColors.ControlText;
            Margin = new Padding(4, 3, 4, 3);
            Name = "ControlPanelForm";
            Text = "Group16_Lu_Cheng_QGame";
            tableLayoutPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel;
        private Label lblControlPanel;
        private Button btnDesign;
        private Button btnPlay;
        private Button btnExit;
        private Label lblQGame;
    }
}
