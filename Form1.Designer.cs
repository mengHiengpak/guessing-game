namespace Game_guess
{
    partial class Form1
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
            label1 = new Label();
            txtAnswer = new TextBox();
            lblResult = new Label();
            pictureBox1 = new PictureBox();
            btnAnswer = new Button();
            btnClear = new Button();
            pictureBox2 = new PictureBox();
            lblScore = new Label();
            lblQuetion = new Label();
            btnStart = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 25F);
            label1.ForeColor = Color.LawnGreen;
            label1.Location = new Point(429, 9);
            label1.Name = "label1";
            label1.Size = new Size(313, 57);
            label1.TabIndex = 0;
            label1.Text = "សំណួរល្បង់ប្រាជ្ញា";
            // 
            // txtAnswer
            // 
            txtAnswer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtAnswer.Location = new Point(408, 231);
            txtAnswer.Multiline = true;
            txtAnswer.Name = "txtAnswer";
            txtAnswer.Size = new Size(292, 75);
            txtAnswer.TabIndex = 2;
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.DimGray;
            lblResult.Font = new Font("Segoe UI", 15F);
            lblResult.ForeColor = SystemColors.ButtonFace;
            lblResult.Location = new Point(43, 231);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(344, 75);
            lblResult.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.dog_reading;
            pictureBox1.Location = new Point(477, 343);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(223, 200);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // btnAnswer
            // 
            btnAnswer.Location = new Point(254, 419);
            btnAnswer.Name = "btnAnswer";
            btnAnswer.Size = new Size(97, 56);
            btnAnswer.TabIndex = 5;
            btnAnswer.Text = "Answer";
            btnAnswer.UseVisualStyleBackColor = true;
            btnAnswer.Click += btnAnswer_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(254, 486);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(205, 56);
            btnClear.TabIndex = 6;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.ErrorImage = Properties.Resources.output_hpa9dl;
            pictureBox2.Image = Properties.Resources.output_hpa9dl;
            pictureBox2.Location = new Point(43, 423);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(187, 120);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // lblScore
            // 
            lblScore.Font = new Font("Segoe UI", 15F);
            lblScore.ForeColor = SystemColors.ButtonHighlight;
            lblScore.Location = new Point(43, 326);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(112, 62);
            lblScore.TabIndex = 8;
            lblScore.Text = "ពិន្ទុ: ";
            lblScore.Click += label3_Click;
            // 
            // lblQuetion
            // 
            lblQuetion.BackColor = Color.White;
            lblQuetion.Font = new Font("Segoe UI", 15F);
            lblQuetion.ForeColor = SystemColors.ActiveCaptionText;
            lblQuetion.Location = new Point(43, 81);
            lblQuetion.Name = "lblQuetion";
            lblQuetion.Size = new Size(657, 128);
            lblQuetion.TabIndex = 9;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(254, 352);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(205, 56);
            btnStart.TabIndex = 10;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // button1
            // 
            button1.Location = new Point(357, 419);
            button1.Name = "button1";
            button1.Size = new Size(102, 56);
            button1.TabIndex = 11;
            button1.Text = "Next";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Indigo;
            ClientSize = new Size(752, 555);
            Controls.Add(button1);
            Controls.Add(btnStart);
            Controls.Add(lblQuetion);
            Controls.Add(lblScore);
            Controls.Add(pictureBox2);
            Controls.Add(btnClear);
            Controls.Add(btnAnswer);
            Controls.Add(pictureBox1);
            Controls.Add(lblResult);
            Controls.Add(txtAnswer);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtAnswer;
        private Label lblResult;
        private PictureBox pictureBox1;
        private Button btnAnswer;
        private Button btnClear;
        private PictureBox pictureBox2;
        private Label lblScore;
        private Label lblQuetion;
        private Button btnStart;
        private Button button1;
    }
}
