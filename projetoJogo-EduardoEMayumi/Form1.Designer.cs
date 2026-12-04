namespace projetoJogo_EduardoEMayumi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btn_jogar = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btn_jogar
            // 
            btn_jogar.BackColor = Color.Transparent;
            btn_jogar.BackgroundImage = (Image)resources.GetObject("btn_jogar.BackgroundImage");
            btn_jogar.BackgroundImageLayout = ImageLayout.Zoom;
            btn_jogar.Cursor = Cursors.Hand;
            btn_jogar.FlatAppearance.BorderSize = 0;
            btn_jogar.FlatStyle = FlatStyle.Flat;
            btn_jogar.Font = new Font("Arial Rounded MT Bold", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_jogar.ForeColor = Color.Transparent;
            btn_jogar.Location = new Point(814, 715);
            btn_jogar.Name = "btn_jogar";
            btn_jogar.Size = new Size(320, 206);
            btn_jogar.TabIndex = 1;
            btn_jogar.UseVisualStyleBackColor = false;
            btn_jogar.Click += btn_jogar_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(413, 137);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1108, 592);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1899, 1023);
            Controls.Add(pictureBox1);
            Controls.Add(btn_jogar);
            Name = "Form1";
            StartPosition = FormStartPosition.Manual;
            Text = "Jogo";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button btn_jogar;
        private PictureBox pictureBox1;
    }
}
