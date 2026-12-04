namespace projetoJogo_EduardoEMayumi
{
    partial class GameOver2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GameOver2));
            button2 = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // button2
            // 
            button2.BackColor = Color.Transparent;
            button2.BackgroundImage = (Image)resources.GetObject("button2.BackgroundImage");
            button2.BackgroundImageLayout = ImageLayout.Zoom;
            button2.ForeColor = Color.Transparent;
            button2.Location = new Point(95, 391);
            button2.Name = "button2";
            button2.Size = new Size(648, 138);
            button2.TabIndex = 12;
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.BackgroundImageLayout = ImageLayout.Zoom;
            button1.ForeColor = Color.Transparent;
            button1.Location = new Point(601, 391);
            button1.Name = "button1";
            button1.Size = new Size(678, 138);
            button1.TabIndex = 11;
            button1.UseVisualStyleBackColor = false;
            // 
            // GameOver2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1368, 746);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "GameOver2";
            Text = "GameOver2";
            ResumeLayout(false);
        }

        #endregion

        private Button button2;
        private Button button1;
    }
}