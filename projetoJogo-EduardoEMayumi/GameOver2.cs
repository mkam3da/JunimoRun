using System;
using System.Windows.Forms;

namespace projetoJogo_EduardoEMayumi
{
    public partial class GameOver2 : Form
    {
        public GameOver2()
        {
            InitializeComponent();

            button1.Click += button1_Click;
            button2.Click += button2_Click;

            Shown += (sender, e) =>
            {
                Musica.Tocar("gameOverMusica.mp3");
            };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Program.AbrirTela(new Games());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Program.AbrirTela(new Form1());
        }
    }
}