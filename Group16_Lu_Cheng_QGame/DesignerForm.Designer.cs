namespace Group16_Lu_Cheng_QGame
{
    partial class DesignerForm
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
            tableLayoutPanel = new TableLayoutPanel();
            panelTop = new Panel();
            lblColumns = new Label();
            lblRows = new Label();
            comboBoxColumns = new ComboBox();
            comboBoxRows = new ComboBox();
            btnSave = new Button();
            btnGenerate = new Button();
            btnExit = new Button();
            btnLoad = new Button();
            lblDesigner = new Label();
            panelLeft = new Panel();
            lblToolbox = new Label();
            btnBlueBox = new Button();
            btnGreenBox = new Button();
            btnRedBox = new Button();
            btnBlueDoor = new Button();
            btnGreenDoor = new Button();
            btnRedDoor = new Button();
            btnWall = new Button();
            btnNone = new Button();
            panelMain = new Panel();
            saveFileDialog = new SaveFileDialog();
            openFileDialog = new OpenFileDialog();
            tableLayoutPanel.SuspendLayout();
            panelTop.SuspendLayout();
            panelLeft.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel
            // 
            tableLayoutPanel.BackColor = Color.FromArgb(40, 40, 40);
            tableLayoutPanel.ColumnCount = 9;
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel.Controls.Add(panelTop, 0, 0);
            tableLayoutPanel.Controls.Add(panelLeft, 0, 1);
            tableLayoutPanel.Controls.Add(panelMain, 1, 1);
            tableLayoutPanel.Dock = DockStyle.Fill;
            tableLayoutPanel.Location = new Point(0, 0);
            tableLayoutPanel.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel.Name = "tableLayoutPanel";
            tableLayoutPanel.RowCount = 2;
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));
            tableLayoutPanel.Size = new Size(1878, 1344);
            tableLayoutPanel.TabIndex = 1;
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(50, 50, 50);
            tableLayoutPanel.SetColumnSpan(panelTop, 9);
            panelTop.Controls.Add(lblColumns);
            panelTop.Controls.Add(lblRows);
            panelTop.Controls.Add(comboBoxColumns);
            panelTop.Controls.Add(comboBoxRows);
            panelTop.Controls.Add(btnSave);
            panelTop.Controls.Add(btnGenerate);
            panelTop.Controls.Add(btnExit);
            panelTop.Controls.Add(btnLoad);
            panelTop.Controls.Add(lblDesigner);
            panelTop.Dock = DockStyle.Fill;
            panelTop.Location = new Point(3, 2);
            panelTop.Margin = new Padding(3, 2, 3, 2);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1872, 130);
            panelTop.TabIndex = 0;
            // 
            // lblColumns
            // 
            lblColumns.Font = new Font("Bahnschrift", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblColumns.ForeColor = Color.White;
            lblColumns.Location = new Point(731, 48);
            lblColumns.Name = "lblColumns";
            lblColumns.Size = new Size(126, 37);
            lblColumns.TabIndex = 26;
            lblColumns.Text = "Columns";
            // 
            // lblRows
            // 
            lblRows.Font = new Font("Bahnschrift", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRows.ForeColor = Color.White;
            lblRows.Location = new Point(480, 48);
            lblRows.Name = "lblRows";
            lblRows.Size = new Size(83, 37);
            lblRows.TabIndex = 25;
            lblRows.Text = "Rows";
            // 
            // comboBoxColumns
            // 
            comboBoxColumns.BackColor = Color.FromArgb(50, 50, 50);
            comboBoxColumns.FlatStyle = FlatStyle.Flat;
            comboBoxColumns.Font = new Font("Bahnschrift", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            comboBoxColumns.ForeColor = Color.White;
            comboBoxColumns.FormattingEnabled = true;
            comboBoxColumns.Location = new Point(863, 48);
            comboBoxColumns.Margin = new Padding(3, 2, 3, 2);
            comboBoxColumns.Name = "comboBoxColumns";
            comboBoxColumns.Size = new Size(140, 37);
            comboBoxColumns.TabIndex = 24;
            // 
            // comboBoxRows
            // 
            comboBoxRows.BackColor = Color.FromArgb(50, 50, 50);
            comboBoxRows.FlatStyle = FlatStyle.Flat;
            comboBoxRows.Font = new Font("Bahnschrift", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            comboBoxRows.ForeColor = Color.White;
            comboBoxRows.FormattingEnabled = true;
            comboBoxRows.Location = new Point(569, 48);
            comboBoxRows.Margin = new Padding(3, 2, 3, 2);
            comboBoxRows.Name = "comboBoxRows";
            comboBoxRows.Size = new Size(140, 37);
            comboBoxRows.TabIndex = 23;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(46, 204, 113);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Bahnschrift", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Image = Properties.Resources.Save;
            btnSave.ImageAlign = ContentAlignment.TopCenter;
            btnSave.Location = new Point(1354, 15);
            btnSave.Margin = new Padding(3, 2, 3, 2);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(130, 100);
            btnSave.TabIndex = 22;
            btnSave.Text = "Save";
            btnSave.TextAlign = ContentAlignment.BottomCenter;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.FromArgb(252, 182, 12);
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Font = new Font("Bahnschrift", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.Image = Properties.Resources.Generate;
            btnGenerate.ImageAlign = ContentAlignment.TopCenter;
            btnGenerate.Location = new Point(1026, 15);
            btnGenerate.Margin = new Padding(3, 2, 3, 2);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(130, 100);
            btnGenerate.TabIndex = 21;
            btnGenerate.Text = "Generate";
            btnGenerate.TextAlign = ContentAlignment.BottomCenter;
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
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
            btnExit.Location = new Point(1518, 15);
            btnExit.Margin = new Padding(3, 2, 3, 2);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(130, 100);
            btnExit.TabIndex = 20;
            btnExit.Text = "Exit";
            btnExit.TextAlign = ContentAlignment.BottomCenter;
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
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
            btnLoad.Location = new Point(1190, 15);
            btnLoad.Margin = new Padding(3, 2, 3, 2);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(130, 100);
            btnLoad.TabIndex = 19;
            btnLoad.Text = "Load";
            btnLoad.TextAlign = ContentAlignment.BottomCenter;
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // lblDesigner
            // 
            lblDesigner.Dock = DockStyle.Fill;
            lblDesigner.Font = new Font("Bahnschrift", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDesigner.ForeColor = Color.White;
            lblDesigner.Location = new Point(0, 0);
            lblDesigner.Name = "lblDesigner";
            lblDesigner.Padding = new Padding(20, 0, 0, 0);
            lblDesigner.Size = new Size(1872, 130);
            lblDesigner.TabIndex = 0;
            lblDesigner.Text = "Designer";
            lblDesigner.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.FromArgb(50, 50, 50);
            panelLeft.Controls.Add(lblToolbox);
            panelLeft.Controls.Add(btnBlueBox);
            panelLeft.Controls.Add(btnGreenBox);
            panelLeft.Controls.Add(btnRedBox);
            panelLeft.Controls.Add(btnBlueDoor);
            panelLeft.Controls.Add(btnGreenDoor);
            panelLeft.Controls.Add(btnRedDoor);
            panelLeft.Controls.Add(btnWall);
            panelLeft.Controls.Add(btnNone);
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.Location = new Point(3, 136);
            panelLeft.Margin = new Padding(3, 2, 3, 2);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(369, 1206);
            panelLeft.TabIndex = 1;
            // 
            // lblToolbox
            // 
            lblToolbox.Font = new Font("Bahnschrift", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblToolbox.ForeColor = Color.White;
            lblToolbox.Location = new Point(-3, 0);
            lblToolbox.Name = "lblToolbox";
            lblToolbox.Size = new Size(372, 132);
            lblToolbox.TabIndex = 10;
            lblToolbox.Text = "Toolbox";
            lblToolbox.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnBlueBox
            // 
            btnBlueBox.BackColor = SystemColors.WindowFrame;
            btnBlueBox.FlatAppearance.BorderSize = 0;
            btnBlueBox.FlatStyle = FlatStyle.Flat;
            btnBlueBox.Font = new Font("Bahnschrift", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBlueBox.ForeColor = Color.White;
            btnBlueBox.Image = Properties.Resources.BlueBox;
            btnBlueBox.ImageAlign = ContentAlignment.MiddleLeft;
            btnBlueBox.Location = new Point(11, 635);
            btnBlueBox.Margin = new Padding(3, 2, 3, 2);
            btnBlueBox.Name = "btnBlueBox";
            btnBlueBox.Size = new Size(350, 80);
            btnBlueBox.TabIndex = 18;
            btnBlueBox.Text = "Blue Box";
            btnBlueBox.UseVisualStyleBackColor = false;
            btnBlueBox.Click += Tool_Click;
            // 
            // btnGreenBox
            // 
            btnGreenBox.BackColor = SystemColors.WindowFrame;
            btnGreenBox.FlatAppearance.BorderSize = 0;
            btnGreenBox.FlatStyle = FlatStyle.Flat;
            btnGreenBox.Font = new Font("Bahnschrift", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGreenBox.ForeColor = Color.White;
            btnGreenBox.Image = Properties.Resources.GreenBox;
            btnGreenBox.ImageAlign = ContentAlignment.MiddleLeft;
            btnGreenBox.Location = new Point(11, 735);
            btnGreenBox.Margin = new Padding(3, 2, 3, 2);
            btnGreenBox.Name = "btnGreenBox";
            btnGreenBox.Size = new Size(350, 80);
            btnGreenBox.TabIndex = 17;
            btnGreenBox.Text = "Green Box";
            btnGreenBox.UseVisualStyleBackColor = false;
            btnGreenBox.Click += Tool_Click;
            // 
            // btnRedBox
            // 
            btnRedBox.BackColor = SystemColors.WindowFrame;
            btnRedBox.FlatAppearance.BorderSize = 0;
            btnRedBox.FlatStyle = FlatStyle.Flat;
            btnRedBox.Font = new Font("Bahnschrift", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRedBox.ForeColor = Color.White;
            btnRedBox.Image = Properties.Resources.RedBox;
            btnRedBox.ImageAlign = ContentAlignment.MiddleLeft;
            btnRedBox.Location = new Point(11, 835);
            btnRedBox.Margin = new Padding(3, 2, 3, 2);
            btnRedBox.Name = "btnRedBox";
            btnRedBox.Size = new Size(350, 80);
            btnRedBox.TabIndex = 16;
            btnRedBox.Text = "Red Box";
            btnRedBox.UseVisualStyleBackColor = false;
            btnRedBox.Click += Tool_Click;
            // 
            // btnBlueDoor
            // 
            btnBlueDoor.BackColor = SystemColors.WindowFrame;
            btnBlueDoor.FlatAppearance.BorderSize = 0;
            btnBlueDoor.FlatStyle = FlatStyle.Flat;
            btnBlueDoor.Font = new Font("Bahnschrift", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBlueDoor.ForeColor = Color.White;
            btnBlueDoor.Image = Properties.Resources.BlueDoor;
            btnBlueDoor.ImageAlign = ContentAlignment.MiddleLeft;
            btnBlueDoor.Location = new Point(11, 335);
            btnBlueDoor.Margin = new Padding(3, 2, 3, 2);
            btnBlueDoor.Name = "btnBlueDoor";
            btnBlueDoor.Size = new Size(350, 80);
            btnBlueDoor.TabIndex = 15;
            btnBlueDoor.Text = "Blue Door";
            btnBlueDoor.UseVisualStyleBackColor = false;
            btnBlueDoor.Click += Tool_Click;
            // 
            // btnGreenDoor
            // 
            btnGreenDoor.BackColor = SystemColors.WindowFrame;
            btnGreenDoor.FlatAppearance.BorderSize = 0;
            btnGreenDoor.FlatStyle = FlatStyle.Flat;
            btnGreenDoor.Font = new Font("Bahnschrift", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGreenDoor.ForeColor = Color.White;
            btnGreenDoor.Image = Properties.Resources.GreenDoor;
            btnGreenDoor.ImageAlign = ContentAlignment.MiddleLeft;
            btnGreenDoor.Location = new Point(11, 435);
            btnGreenDoor.Margin = new Padding(3, 2, 3, 2);
            btnGreenDoor.Name = "btnGreenDoor";
            btnGreenDoor.Size = new Size(350, 80);
            btnGreenDoor.TabIndex = 14;
            btnGreenDoor.Text = "Green Door";
            btnGreenDoor.UseVisualStyleBackColor = false;
            btnGreenDoor.Click += Tool_Click;
            // 
            // btnRedDoor
            // 
            btnRedDoor.BackColor = SystemColors.WindowFrame;
            btnRedDoor.FlatAppearance.BorderSize = 0;
            btnRedDoor.FlatStyle = FlatStyle.Flat;
            btnRedDoor.Font = new Font("Bahnschrift", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRedDoor.ForeColor = Color.White;
            btnRedDoor.Image = Properties.Resources.RedDoor;
            btnRedDoor.ImageAlign = ContentAlignment.MiddleLeft;
            btnRedDoor.Location = new Point(11, 535);
            btnRedDoor.Margin = new Padding(3, 2, 3, 2);
            btnRedDoor.Name = "btnRedDoor";
            btnRedDoor.Size = new Size(350, 80);
            btnRedDoor.TabIndex = 13;
            btnRedDoor.Text = "Red Door";
            btnRedDoor.UseVisualStyleBackColor = false;
            btnRedDoor.Click += Tool_Click;
            // 
            // btnWall
            // 
            btnWall.BackColor = SystemColors.WindowFrame;
            btnWall.FlatAppearance.BorderSize = 0;
            btnWall.FlatStyle = FlatStyle.Flat;
            btnWall.Font = new Font("Bahnschrift", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnWall.ForeColor = Color.White;
            btnWall.Image = Properties.Resources.Wall;
            btnWall.ImageAlign = ContentAlignment.MiddleLeft;
            btnWall.Location = new Point(11, 235);
            btnWall.Margin = new Padding(3, 2, 3, 2);
            btnWall.Name = "btnWall";
            btnWall.Size = new Size(350, 80);
            btnWall.TabIndex = 12;
            btnWall.Text = "Wall";
            btnWall.UseVisualStyleBackColor = false;
            btnWall.Click += Tool_Click;
            // 
            // btnNone
            // 
            btnNone.BackColor = SystemColors.WindowFrame;
            btnNone.FlatAppearance.BorderSize = 0;
            btnNone.FlatStyle = FlatStyle.Flat;
            btnNone.Font = new Font("Bahnschrift", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNone.ForeColor = Color.White;
            btnNone.Image = Properties.Resources.None;
            btnNone.ImageAlign = ContentAlignment.MiddleLeft;
            btnNone.Location = new Point(11, 135);
            btnNone.Margin = new Padding(3, 2, 3, 2);
            btnNone.Name = "btnNone";
            btnNone.Size = new Size(350, 80);
            btnNone.TabIndex = 11;
            btnNone.Text = "None";
            btnNone.UseVisualStyleBackColor = false;
            btnNone.Click += Tool_Click;
            // 
            // panelMain
            // 
            panelMain.AutoScroll = true;
            tableLayoutPanel.SetColumnSpan(panelMain, 8);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(378, 136);
            panelMain.Margin = new Padding(3, 2, 3, 2);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1497, 1206);
            panelMain.TabIndex = 2;
            // 
            // openFileDialog
            // 
            openFileDialog.FileName = "openFileDialog1";
            // 
            // DesignerForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1878, 1344);
            Controls.Add(tableLayoutPanel);
            Margin = new Padding(3, 2, 3, 2);
            Name = "DesignerForm";
            Text = "Group16_Lu_Cheng_QGame";
            tableLayoutPanel.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel;
        private Panel panelTop;
        private Panel panelLeft;
        private Label lblDesigner;
        private Button btnNone;
        private Button btnWall;
        private Button btnRedDoor;
        private Button btnBlueDoor;
        private Button btnGreenDoor;
        private Button btnRedBox;
        private Button btnGreenBox;
        private Button btnBlueBox;
        private Label lblToolbox;
        private Label lblColumns;
        private Button btnLoad;
        private Button btnExit;
        private Button btnSave;
        private Button btnGenerate;
        private ComboBox comboBoxRows;
        private ComboBox comboBoxColumns;
        private Label lblRows;
        private Label label2;
        private Panel panelMain;
        private SaveFileDialog saveFileDialog;
        private OpenFileDialog openFileDialog;
    }
}