namespace WindowsFormsApp1
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblTurnTitle = new System.Windows.Forms.Label();
            this.lblWinnerTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTurn = new System.Windows.Forms.Label();
            this.lblWinner = new System.Windows.Forms.Label();
            this.btnRestart = new System.Windows.Forms.Button();
            this.pic1 = new System.Windows.Forms.PictureBox();
            this.pic4 = new System.Windows.Forms.PictureBox();
            this.pic7 = new System.Windows.Forms.PictureBox();
            this.pic2 = new System.Windows.Forms.PictureBox();
            this.pic3 = new System.Windows.Forms.PictureBox();
            this.pic5 = new System.Windows.Forms.PictureBox();
            this.pic6 = new System.Windows.Forms.PictureBox();
            this.pic8 = new System.Windows.Forms.PictureBox();
            this.pic9 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pic1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic9)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTurnTitle
            // 
            this.lblTurnTitle.AutoSize = true;
            this.lblTurnTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTurnTitle.ForeColor = System.Drawing.Color.Yellow;
            this.lblTurnTitle.Location = new System.Drawing.Point(94, 109);
            this.lblTurnTitle.Name = "lblTurnTitle";
            this.lblTurnTitle.Size = new System.Drawing.Size(99, 42);
            this.lblTurnTitle.TabIndex = 0;
            this.lblTurnTitle.Text = "Turn";
            // 
            // lblWinnerTitle
            // 
            this.lblWinnerTitle.AutoSize = true;
            this.lblWinnerTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWinnerTitle.ForeColor = System.Drawing.Color.Yellow;
            this.lblWinnerTitle.Location = new System.Drawing.Point(77, 228);
            this.lblWinnerTitle.Name = "lblWinnerTitle";
            this.lblWinnerTitle.Size = new System.Drawing.Size(142, 42);
            this.lblWinnerTitle.TabIndex = 1;
            this.lblWinnerTitle.Text = "Winner";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.SystemColors.Window;
            this.lblTitle.Location = new System.Drawing.Point(337, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(398, 51);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Tic-Tac-Toe Game";
            // 
            // lblTurn
            // 
            this.lblTurn.AutoSize = true;
            this.lblTurn.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTurn.ForeColor = System.Drawing.Color.White;
            this.lblTurn.Location = new System.Drawing.Point(65, 165);
            this.lblTurn.Name = "lblTurn";
            this.lblTurn.Size = new System.Drawing.Size(163, 42);
            this.lblTurn.TabIndex = 3;
            this.lblTurn.Text = "Player 1";
            // 
            // lblWinner
            // 
            this.lblWinner.AutoSize = true;
            this.lblWinner.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWinner.ForeColor = System.Drawing.Color.Lime;
            this.lblWinner.Location = new System.Drawing.Point(40, 282);
            this.lblWinner.Name = "lblWinner";
            this.lblWinner.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblWinner.Size = new System.Drawing.Size(219, 42);
            this.lblWinner.TabIndex = 4;
            this.lblWinner.Text = "In Progress";
            // 
            // btnRestart
            // 
            this.btnRestart.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnRestart.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestart.ForeColor = System.Drawing.Color.White;
            this.btnRestart.Location = new System.Drawing.Point(28, 378);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(246, 57);
            this.btnRestart.TabIndex = 5;
            this.btnRestart.Text = "Restart";
            this.btnRestart.UseVisualStyleBackColor = false;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            // 
            // pic1
            // 
            this.pic1.Image = ((System.Drawing.Image)(resources.GetObject("pic1.Image")));
            this.pic1.Location = new System.Drawing.Point(374, 99);
            this.pic1.Name = "pic1";
            this.pic1.Size = new System.Drawing.Size(100, 98);
            this.pic1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic1.TabIndex = 6;
            this.pic1.TabStop = false;
            this.pic1.Tag = "?";
            this.pic1.Click += new System.EventHandler(this.pic1_Click);
            this.pic1.MouseHover += new System.EventHandler(this.pic1_MouseHover);
            // 
            // pic4
            // 
            this.pic4.Image = ((System.Drawing.Image)(resources.GetObject("pic4.Image")));
            this.pic4.Location = new System.Drawing.Point(374, 235);
            this.pic4.Name = "pic4";
            this.pic4.Size = new System.Drawing.Size(100, 98);
            this.pic4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic4.TabIndex = 7;
            this.pic4.TabStop = false;
            this.pic4.Tag = "?";
            this.pic4.Click += new System.EventHandler(this.pic4_Click);
            this.pic4.MouseHover += new System.EventHandler(this.pic4_MouseHover);
            // 
            // pic7
            // 
            this.pic7.Image = ((System.Drawing.Image)(resources.GetObject("pic7.Image")));
            this.pic7.Location = new System.Drawing.Point(374, 357);
            this.pic7.Name = "pic7";
            this.pic7.Size = new System.Drawing.Size(100, 98);
            this.pic7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic7.TabIndex = 8;
            this.pic7.TabStop = false;
            this.pic7.Tag = "?";
            this.pic7.Click += new System.EventHandler(this.pic7_Click);
            this.pic7.MouseHover += new System.EventHandler(this.pic7_MouseHover);
            // 
            // pic2
            // 
            this.pic2.Image = ((System.Drawing.Image)(resources.GetObject("pic2.Image")));
            this.pic2.Location = new System.Drawing.Point(521, 99);
            this.pic2.Name = "pic2";
            this.pic2.Size = new System.Drawing.Size(100, 98);
            this.pic2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic2.TabIndex = 9;
            this.pic2.TabStop = false;
            this.pic2.Tag = "?";
            this.pic2.Click += new System.EventHandler(this.pic2_Click);
            this.pic2.MouseHover += new System.EventHandler(this.pic2_MouseHover);
            // 
            // pic3
            // 
            this.pic3.Image = ((System.Drawing.Image)(resources.GetObject("pic3.Image")));
            this.pic3.Location = new System.Drawing.Point(663, 99);
            this.pic3.Name = "pic3";
            this.pic3.Size = new System.Drawing.Size(100, 98);
            this.pic3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic3.TabIndex = 10;
            this.pic3.TabStop = false;
            this.pic3.Tag = "?";
            this.pic3.Click += new System.EventHandler(this.pic3_Click);
            this.pic3.MouseHover += new System.EventHandler(this.pic3_MouseHover);
            // 
            // pic5
            // 
            this.pic5.Image = ((System.Drawing.Image)(resources.GetObject("pic5.Image")));
            this.pic5.Location = new System.Drawing.Point(521, 237);
            this.pic5.Name = "pic5";
            this.pic5.Size = new System.Drawing.Size(100, 96);
            this.pic5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic5.TabIndex = 11;
            this.pic5.TabStop = false;
            this.pic5.Tag = "?";
            this.pic5.Click += new System.EventHandler(this.pic5_Click);
            this.pic5.MouseHover += new System.EventHandler(this.pic5_MouseHover);
            // 
            // pic6
            // 
            this.pic6.Image = ((System.Drawing.Image)(resources.GetObject("pic6.Image")));
            this.pic6.Location = new System.Drawing.Point(663, 237);
            this.pic6.Name = "pic6";
            this.pic6.Size = new System.Drawing.Size(100, 96);
            this.pic6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic6.TabIndex = 12;
            this.pic6.TabStop = false;
            this.pic6.Tag = "?";
            this.pic6.Click += new System.EventHandler(this.pic6_Click);
            this.pic6.MouseHover += new System.EventHandler(this.pic6_MouseHover);
            // 
            // pic8
            // 
            this.pic8.Image = ((System.Drawing.Image)(resources.GetObject("pic8.Image")));
            this.pic8.Location = new System.Drawing.Point(521, 357);
            this.pic8.Name = "pic8";
            this.pic8.Size = new System.Drawing.Size(100, 98);
            this.pic8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic8.TabIndex = 13;
            this.pic8.TabStop = false;
            this.pic8.Tag = "?";
            this.pic8.Click += new System.EventHandler(this.pic8_Click);
            this.pic8.MouseHover += new System.EventHandler(this.pic8_MouseHover);
            // 
            // pic9
            // 
            this.pic9.Image = ((System.Drawing.Image)(resources.GetObject("pic9.Image")));
            this.pic9.Location = new System.Drawing.Point(663, 357);
            this.pic9.Name = "pic9";
            this.pic9.Size = new System.Drawing.Size(100, 98);
            this.pic9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic9.TabIndex = 14;
            this.pic9.TabStop = false;
            this.pic9.Tag = "?";
            this.pic9.Click += new System.EventHandler(this.pic9_Click);
            this.pic9.MouseHover += new System.EventHandler(this.pic9_MouseHover);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlText;
            this.ClientSize = new System.Drawing.Size(841, 493);
            this.Controls.Add(this.pic9);
            this.Controls.Add(this.pic8);
            this.Controls.Add(this.pic6);
            this.Controls.Add(this.pic5);
            this.Controls.Add(this.pic3);
            this.Controls.Add(this.pic2);
            this.Controls.Add(this.pic7);
            this.Controls.Add(this.pic4);
            this.Controls.Add(this.pic1);
            this.Controls.Add(this.btnRestart);
            this.Controls.Add(this.lblWinner);
            this.Controls.Add(this.lblTurn);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblWinnerTitle);
            this.Controls.Add(this.lblTurnTitle);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.pic1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic9)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTurnTitle;
        private System.Windows.Forms.Label lblWinnerTitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTurn;
        private System.Windows.Forms.Label lblWinner;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.PictureBox pic1;
        private System.Windows.Forms.PictureBox pic4;
        private System.Windows.Forms.PictureBox pic7;
        private System.Windows.Forms.PictureBox pic2;
        private System.Windows.Forms.PictureBox pic3;
        private System.Windows.Forms.PictureBox pic5;
        private System.Windows.Forms.PictureBox pic6;
        private System.Windows.Forms.PictureBox pic8;
        private System.Windows.Forms.PictureBox pic9;
    }
}

