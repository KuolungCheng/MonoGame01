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
            txtBoxNumber = new TextBox();
            txtMoveNumber = new TextBox();
            lblBoxNumber = new Label();
            lblMoveNumber = new Label();
            btnLoad = new Button();
            lblTtile = new Label();
            panelMain = new Panel();
            btnLeftArrow = new Button();
            btnRightArrow = new Button();
            btnDownArrow = new Button();
            btnUpArrow = new Button();
            panelControl.SuspendLayout();
            SuspendLayout();
            // 
            // panelControl
            // 
            panelControl.Controls.Add(txtBoxNumber);
            panelControl.Controls.Add(txtMoveNumber);
            panelControl.Controls.Add(lblBoxNumber);
            panelControl.Controls.Add(lblMoveNumber);
            panelControl.Controls.Add(btnLoad);
            panelControl.Controls.Add(lblTtile);
            panelControl.Location = new Point(1599, -3);
            panelControl.Name = "panelControl";
            panelControl.Size = new Size(316, 696);
            panelControl.TabIndex = 0;
            // 
            // txtBoxNumber
            // 
            txtBoxNumber.Location = new Point(113, 550);
            txtBoxNumber.Name = "txtBoxNumber";
            txtBoxNumber.ReadOnly = true;
            txtBoxNumber.Size = new Size(110, 39);
            txtBoxNumber.TabIndex = 5;
            txtBoxNumber.Text = "0";
            txtBoxNumber.TextAlign = HorizontalAlignment.Center;
            // 
            // txtMoveNumber
            // 
            txtMoveNumber.Location = new Point(113, 382);
            txtMoveNumber.Name = "txtMoveNumber";
            txtMoveNumber.ReadOnly = true;
            txtMoveNumber.Size = new Size(110, 39);
            txtMoveNumber.TabIndex = 4;
            txtMoveNumber.Text = "0";
            txtMoveNumber.TextAlign = HorizontalAlignment.Center;
            // 
            // lblBoxNumber
            // 
            lblBoxNumber.AutoSize = true;
            lblBoxNumber.Location = new Point(60, 493);
            lblBoxNumber.Name = "lblBoxNumber";
            lblBoxNumber.Size = new Size(205, 32);
            lblBoxNumber.TabIndex = 3;
            lblBoxNumber.Text = "Number of Boxes:";
            // 
            // lblMoveNumber
            // 
            lblMoveNumber.AutoSize = true;
            lblMoveNumber.Location = new Point(51, 326);
            lblMoveNumber.Name = "lblMoveNumber";
            lblMoveNumber.Size = new Size(214, 32);
            lblMoveNumber.TabIndex = 2;
            lblMoveNumber.Text = "Number of Moves:";
            // 
            // btnLoad
            // 
            btnLoad.Image = Properties.Resources.open_file_24;
            btnLoad.ImageAlign = ContentAlignment.TopCenter;
            btnLoad.Location = new Point(102, 137);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(132, 102);
            btnLoad.TabIndex = 1;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // lblTtile
            // 
            lblTtile.AutoSize = true;
            lblTtile.Location = new Point(91, 39);
            lblTtile.Name = "lblTtile";
            lblTtile.Size = new Size(157, 32);
            lblTtile.TabIndex = 0;
            lblTtile.Text = "Control Panel";
            // 
            // panelMain
            // 
            panelMain.Location = new Point(-2, -3);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1602, 1599);
            panelMain.TabIndex = 1;
            // 
            // btnLeftArrow
            // 
            btnLeftArrow.Image = Properties.Resources.left_arrow_24;
            btnLeftArrow.Location = new Point(1634, 845);
            btnLeftArrow.Name = "btnLeftArrow";
            btnLeftArrow.Size = new Size(73, 64);
            btnLeftArrow.TabIndex = 2;
            btnLeftArrow.UseVisualStyleBackColor = true;
            btnLeftArrow.Click += btnLeftArrow_Click;
            // 
            // btnRightArrow
            // 
            btnRightArrow.Image = Properties.Resources.right_arrow_24;
            btnRightArrow.Location = new Point(1813, 845);
            btnRightArrow.Name = "btnRightArrow";
            btnRightArrow.Size = new Size(73, 64);
            btnRightArrow.TabIndex = 3;
            btnRightArrow.UseVisualStyleBackColor = true;
            btnRightArrow.Click += btnRightArrow_Click;
            // 
            // btnDownArrow
            // 
            btnDownArrow.Image = Properties.Resources.down_arrow_24;
            btnDownArrow.Location = new Point(1722, 924);
            btnDownArrow.Name = "btnDownArrow";
            btnDownArrow.Size = new Size(73, 64);
            btnDownArrow.TabIndex = 4;
            btnDownArrow.UseVisualStyleBackColor = true;
            btnDownArrow.Click += btnDownArrow_Click;
            // 
            // btnUpArrow
            // 
            btnUpArrow.Image = Properties.Resources.up_arrow_24;
            btnUpArrow.Location = new Point(1722, 771);
            btnUpArrow.Name = "btnUpArrow";
            btnUpArrow.Size = new Size(73, 64);
            btnUpArrow.TabIndex = 5;
            btnUpArrow.UseVisualStyleBackColor = true;
            btnUpArrow.Click += btnUpArrow_Click;
            // 
            // PlayForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1911, 1597);
            Controls.Add(btnUpArrow);
            Controls.Add(btnDownArrow);
            Controls.Add(btnRightArrow);
            Controls.Add(btnLeftArrow);
            Controls.Add(panelMain);
            Controls.Add(panelControl);
            Name = "PlayForm";
            Text = "PlayForm";
            panelControl.ResumeLayout(false);
            panelControl.PerformLayout();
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
        private Label lblTtile;
        private Button btnLeftArrow;
        private Button btnRightArrow;
        private Button btnDownArrow;
        private Button btnUpArrow;
    }
}