
using System;
using System.Windows.Forms;

namespace projetoJogo_EduardoEMayumi
{
    public partial class Vitoria : Form
    {
        public Vitoria()
        {
            InitializeComponent();

            button1.Click += button1_Click;
            button2.Click += button2_Click;

            Shown += (sender, e) =>
            {
                Musica.Tocar("vitoriaMusica.mp3");
            };
        }

        public Vitoria(int pontos) : this()
        {
            label1.Text = pontos.ToString();
        }

        private void Vitoria_Load(object sender, EventArgs e)
        {
            // GIFs dos junimos com a fruta
            AnimarGif(pictureBox2);
            AnimarGif(pictureBox3);
            AnimarGif(pictureBox4);
            AnimarGif(pictureBox5);

            // GIFs dos cinco junimos
            AnimarGif(pictureBox6);
            AnimarGif(pictureBox7);
        }

        private void AnimarGif(PictureBox pictureBox)
        {
            if (pictureBox.BackgroundImage != null)
            {
                pictureBox.Image = pictureBox.BackgroundImage;

                pictureBox.BackgroundImage = null;

                pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            }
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
