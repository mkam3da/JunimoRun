using System;
using System.Windows.Forms;

namespace projetoJogo_EduardoEMayumi
{
    internal static class Program
    {
        private static ApplicationContext contexto = null!;

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            contexto = new ApplicationContext(new Form1());

            try
            {
                Application.Run(contexto);
            }
            finally
            {
                Musica.Parar();
            }
        }

        public static void AbrirTela(Form novaTela)
        {
            Form? telaAnterior = contexto.MainForm;

            Musica.Parar();

            contexto.MainForm = novaTela;

            telaAnterior?.Close();

            novaTela.Show();
        }
    }
}