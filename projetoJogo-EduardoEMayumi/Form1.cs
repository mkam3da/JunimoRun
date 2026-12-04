namespace projetoJogo_EduardoEMayumi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Shown += (sender, e) =>
            {
                Musica.Tocar("menuMusica.mp3");
            };
        }

        private void btn_jogar_Click(object sender, EventArgs e)
        {
            Program.AbrirTela(new Games());
        }
    }
}
