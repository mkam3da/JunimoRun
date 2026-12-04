using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace projetoJogo_EduardoEMayumi
{
    public class Estrela : PictureBox
    {
        public Estrela(int x, int y)
        {
            Size = new Size(70, 70);

            SizeMode = PictureBoxSizeMode.StretchImage;

            BackColor = Color.Transparent;

            Left = x;
            Top = y;

            string caminhoImagem = Path.Combine(
                Application.StartupPath,
                "assets",
                "starfruit.png"
            );

            if (File.Exists(caminhoImagem))
            {
                Image = Image.FromFile(caminhoImagem);
            }
            else
            {
                BackColor = Color.Gold;
            }
        }
    }
}