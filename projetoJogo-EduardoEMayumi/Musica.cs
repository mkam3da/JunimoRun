
using System;
using System.IO;
using System.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace projetoJogo_EduardoEMayumi
{
    internal static class Musica
    {
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        private static extern uint mciSendString(
            string comando,
            StringBuilder? retorno,
            int tamanho,
            IntPtr callback
        );

        private static System.Windows.Forms.Timer? timerMusica;

        private static uint Executar(string comando)
        {
            return mciSendString(
                comando, null, 0, IntPtr.Zero
            );
        }

        public static void Tocar(string nomeArquivo)
        {
            Parar();

            string caminho = Path.Combine(
                Application.StartupPath,
                "assets",
                nomeArquivo
            );

            // Não causa erro se a música ainda não existir
            if (!File.Exists(caminho))
            {
                return;
            }

            uint erro = Executar(
                $"open \"{caminho}\" type mpegvideo alias musica"
            );

            if (erro != 0)
            {
                return;
            }

            // Inicia a reprodução em loop
            if (Executar("play musica from 0 repeat") != 0)
            {
                if (Executar("play musica from 0") != 0)
                {
                    Parar();
                    return;
                }
            }

            // Garante a repetição caso o dispositivo
            // não ofereça suporte ao comando repeat
            timerMusica = new System.Windows.Forms.Timer();

            timerMusica.Interval = 200;

            timerMusica.Tick += (sender, e) =>
            {
                StringBuilder estado = new StringBuilder(128);

                uint resultado = mciSendString(
                    "status musica mode",
                    estado,
                    estado.Capacity,
                    IntPtr.Zero
                );

                if (resultado == 0 &&
                    estado.ToString().Trim() == "stopped")
                {
                    Executar("play musica from 0");
                }
            };

            timerMusica.Start();
        }

        public static void Parar()
        {
            if (timerMusica != null)
            {
                timerMusica.Stop();
                timerMusica.Dispose();
                timerMusica = null;
            }

            Executar("stop musica");
            Executar("close musica");
        }
    }
}
