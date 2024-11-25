namespace Group16_Lu_Cheng_QGame
{
    partial class PlayForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelControl = new Panel();
            lblGameStatus = new Label();
            txtBoxNumber = new TextBox();
            txtMoveNumber = new TextBox();
            btnUpArrow = new Button();
            lblBoxNumber = new Label();
            btnDownArrow = new Button();
            btnLeftArrow = new Button();
            btnRightArrow = new Button();
            lblMoveNumber = new Label();
            btnLoad = new Button();
            panelMain = new Panel();
            tableLayoutPanel = new TableLayoutPanel();
            panelTop = new Panel();
            btnExit = new Button();
            lblPlay = new Label();
            panelControl.SuspendLayout();
            tableLayoutPanel.SuspendLayout();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // panelControl
            // 
            panelControl.BackColor = Color.FromArgb(50, 50, 50);
            tableLayoutPanel.SetColumnSpan(panelControl, 3);
            panelControl.Controls.Add(lblGameStatus);
            panelControl.Controls.Add(txtBoxNumber);
            panelControl.Controls.Add(txtMoveNumber);
            panelControl.Controls.Add(btnUpArrow);
            panelControl.Controls.Add(lblBoxNumber);
            panelControl.Controls.Add(btnDownArrow);
            panelControl.Controls.Add(btnLeftArrow);
            panelControl.Controls.Add(btnRightArrow);
            panelControl.Controls.Add(lblMoveNumber);
            panelControl.Dock = DockStyle.Left;
            panelControl.Location = new Point(2, 136);
            panelControl.Margin = new Padding(2);
            panelControl.Name = "panelControl";
            tableLayoutPanel.SetRowSpan(panelControl, 4);
            panelControl.Size = new Size(369, 1206);
            panelControl.TabIndex = 0;
            // 
            // lblGameStatus
            // 
            lblGameStatus.Font = new Font("Bahnschrift", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGameStatus.ForeColor = Color.White;
            lblGameStatus.Location = new Point(-2, 0);
            lblGameStatus.Name = "lblGameStatus";
            lblGameStatus.Size = new Size(372, 132);
            lblGameStatus.TabIndex = 11;
            lblGameStatus.Text = "Game Status";
            lblGameStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtBoxNumber
            // 
            txtBoxNumber.BackColor = Color.FromArgb(50, 50, 50);
            txtBoxNumber.BorderStyle = BorderStyle.None;
            txtBoxNumber.Font = new Font("Bahnschrift", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtBoxNumber.ForeColor = Color.FromArgb(252, 182, 12);
            txtBoxNumber.Location = new Point(-2, 388);
            txtBoxNumber.Margin = new Padding(2);
            txtBoxNumber.Name = "txtBoxNumber";
            txtBoxNumber.ReadOnly = true;
            txtBoxNumber.Size = new Size(372, 44);
            txtBoxNumber.TabIndex = 5;
            txtBoxNumber.Text = "0";
            txtBoxNumber.TextAlign = HorizontalAlignment.Center;
            // 
            // txtMoveNumber
            // 
            txtMoveNumber.BackColor = Color.FromArgb(50, 50, 50);
            txtMoveNumber.BorderStyle = BorderStyle.None;
            txtMoveNumber.Font = new Font("Bahnschrift", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtMoveNumber.ForeColor = Color.FromArgb(252, 182, 12);
            txtMoveNumber.Location = new Point(-2, 238);
            txtMoveNumber.Margin = new Padding(2);
            txtMoveNumber.Name = "txtMoveNumber";
            txtMoveNumber.ReadOnly = true;
            txtMoveNumber.Size = new Size(372, 39);
            txtMoveNumber.TabIndex = 4;
            txtMoveNumber.Text = "0";
            txtMoveNumber.TextAlign = HorizontalAlignment.Center;
            // 
            // btnUpArrow
            // 
            btnUpArrow.BackColor = Color.FromArgb(50, 50, 50);
            btnUpArrow.FlatAppearance.BorderSize = 0;
            btnUpArrow.FlatStyle = FlatStyle.Flat;
            btnUpArrow.ForeColor = Color.FromArgb(50, 50, 50);
            btnUpArrow.Image = Properties.Resources.arrowUp;
            btnUpArrow.Location = new Point(134, 501);
            btnUpArrow.Margin = new Padding(2);
            btnUpArrow.Name = "btnUpArrow";
            btnUpArrow.Size = new Size(100, 100);
            btnUpArrow.TabIndex = 5;
            btnUpArrow.UseVisualStyleBackColor = false;
            btnUpArrow.Click += btnUpArrow_Click;
            // 
            // lblBoxNumber
            // 
            lblBoxNumber.FlatStyle = FlatStyle.Flat;
            lblBoxNumber.Font = new Font("Bahnschrift", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBoxNumber.ForeColor = Color.FromArgb(252, 182, 12);
            lblBoxNumber.Location = new Point(-2, 288);
            lblBoxNumber.Margin = new Padding(2, 0, 2, 0);
            lblBoxNumber.Name = "lblBoxNumber";
            lblBoxNumber.Size = new Size(372, 90);
            lblBoxNumber.TabIndex = 3;
            lblBoxNumber.Text = "Number of Boxes:";
            lblBoxNumber.TextAlign = ContentAlignment.BottomCenter;
            // 
            // btnDownArrow
            // 
            btnDownArrow.FlatAppearance.BorderSize = 0;
            btnDownArrow.FlatStyle = FlatStyle.Flat;
            btnDownArrow.ForeColor = Color.FromArgb(50, 50, 50);
            btnDownArrow.Image = Properties.Resources.arrowDown;
            btnDownArrow.Location = new Point(134, 681);
            btnDownArrow.Margin = new Padding(2);
            btnDownArrow.Name = "btnDownArrow";
            btnDownArrow.Size = new Size(100, 100);
            btnDownArrow.TabIndex = 4;
            btnDownArrow.UseVisualStyleBackColor = true;
            btnDownArrow.Click += btnDownArrow_Click;
            // 
            // btnLeftArrow
            // 
            btnLeftArrow.BackColor = Color.FromArgb(50, 50, 50);
            btnLeftArrow.FlatAppearance.BorderSize = 0;
            btnLeftArrow.FlatStyle = FlatStyle.Flat;
            btnLeftArrow.ForeColor = Color.FromArgb(50, 50, 50);
            btnLeftArrow.Image = Properties.Resources.arrowLeft;
            btnLeftArrow.Location = new Point(42, 591);
            btnLeftArrow.Margin = new Padding(2);
            btnLeftArrow.Name = "btnLeftArrow";
            btnLeftArrow.Size = new Size(100, 100);
            btnLeftArrow.TabIndex = 2;
            btnLeftArrow.UseVisualStyleBackColor = false;
            btnLeftArrow.Click += btnLeftArrow_Click;
            // 
            // btnRightArrow
            // 
            btnRightArrow.FlatAppearance.BorderSize = 0;
            btnRightArrow.FlatStyle = FlatStyle.Flat;
            btnRightArrow.ForeColor = Color.FromArgb(50, 50, 50);
            btnRightArrow.Image = Properties.Resources.arrowRight;
            btnRightArrow.Location = new Point(227, 591);
            btnRightArrow.Margin = new Padding(2);
            btnRightArrow.Name = "btnRightArrow";
            btnRightArrow.Size = new Size(100, 100);
            btnRightArrow.TabIndex = 3;
            btnRightArrow.UseVisualStyleBackColor = true;
            btnRightArrow.Click += btnRightArrow_Click;
            // 
            // lblMoveNumber
            // 
            lblMoveNumber.Font = new Font("Bahnschrift", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMoveNumber.ForeColor = Color.FromArgb(252, 182, 12);
            lblMoveNumber.Location = new Point(-2, 138);
            lblMoveNumber.Margin = new Padding(2, 0, 2, 0);
            lblMoveNumber.Name = "lblMoveNumber";
            lblMoveNumber.Size = new Size(372, 90);
            lblMoveNumber.TabIndex = 2;
            lblMoveNumber.Text = "Number of Moves:";
            lblMoveNumber.TextAlign = ContentAlignment.BottomCenter;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.FromArgb(52, 152, 219);
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Bahnschrift", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLoad.ForeColor = Color.White;
            btnLoad.Image = Properties.Resources.Load;
            btnLoad.ImageAlign = ContentAlignment.TopCenter;
            btnLoad.Location = new Point(475, 15);
            btnLoad.Margin = new Padding(3, 2, 3, 2);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(130, 100);
            btnLoad.TabIndex = 1;
            btnLoad.Text = "Load";
            btnLoad.TextAlign = ContentAlignment.BottomCenter;
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // panelMain
            // 
            panelMain.AutoScroll = true;
            panelMain.BackColor = Color.FromArgb(40, 40, 40);
            tableLayoutPanel.SetColumnSpan(panelMain, 8);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(377, 136);
            panelMain.Margin = new Padding(2);
            panelMain.Name = "panelMain";
            tableLayoutPanel.SetRowSpan(panelMain, 4);
            panelMain.Size = new Size(1499, 1206);
            panelMain.TabIndex = 1;
            // 
            // tableLayoutPanel
            // 
            tableLayoutPanel.BackColor = Color.FromArgb(40, 40, 40);
            tableLayoutPanel.ColumnCount = 11;
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.6F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.8F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.6F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9.904154F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10.01065F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel.Controls.Add(panelControl, 0, 1);
            tableLayoutPanel.Controls.Add(panelMain, 3, 1);
            tableLayoutPanel.Controls.Add(panelTop, 0, 0);
            tableLayoutPanel.Dock = DockStyle.Fill;
            tableLayoutPanel.Location = new Point(0, 0);
            tableLayoutPanel.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel.Name = "tableLayoutPanel";
            tableLayoutPanel.RowCount = 5;
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel.Size = new Size(1878, 1344);
            tableLayoutPanel.TabIndex = 1;
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(50, 50, 50);
            tableLayoutPanel.SetColumnSpan(panelTop, 11);
            panelTop.Controls.Add(btnLoad);
            panelTop.Controls.Add(btnExit);
            panelTop.Controls.Add(lblPlay);
            panelTop.Dock = DockStyle.Fill;
            panelTop.Location = new Point(3, 3);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1872, 128);
            panelTop.TabIndex = 2;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(231, 76, 60);
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Bahnschrift", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.White;
            btnExit.Image = Properties.Resources.ExitDesigner;
            btnExit.ImageAlign = ContentAlignment.TopCenter;
            btnExit.Location = new Point(640, 15);
            btnExit.Margin = new Padding(3, 2, 3, 2);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(130, 100);
            btnExit.TabIndex = 21;
            btnExit.Text = "Exit";
            btnExit.TextAlign = ContentAlignment.BottomCenter;
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // lblPlay
            // 
            lblPlay.Dock = DockStyle.Fill;
            lblPlay.Font = new Font("Bahnschrift", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPlay.ForeColor = Color.White;
            lblPlay.Location = new Point(0, 0);
            lblPlay.Name = "lblPlay";
            lblPlay.Padding = new Padding(20, 0, 0, 0);
            lblPlay.Size = new Size(1872, 128);
            lblPlay.TabIndex = 0;
            lblPlay.Text = "Play";
            lblPlay.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // PlayForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1878, 1344);
            Controls.Add(tableLayoutPanel);
            Margin = new Padding(2);
            Name = "PlayForm";
            Text = "Group16_Lu_Cheng_QGame";
            panelControl.ResumeLayout(false);
            panelControl.PerformLayout();
            tableLayoutPanel.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelControl;
        private Panel panelMain;
        private TextBox txtBoxNumber;
        private TextBox txtMoveNumber;
        private Label lblBoxNumber;
        private Label lblMoveNumber;
        private Button btnLoad;
        private Button btnLeftArrow;
        private Button btnRightArrow;
        private Button btnDownArrow;
        private Button btnUpArrow;
        private TableLayoutPanel tableLayoutPanel;
        private Panel panelTop;
        private Label lblPlay;
        private Button btnExit;
        private Label lblGameStatus;
    }
}