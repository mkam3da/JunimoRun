using System;
using System.Drawing;
using System.Windows.Forms;

namespace projetoJogo_EduardoEMayumi
{
    public partial class Games : Form
    {
        private Player jogador;
        private List<Enemy> inimigos =new List<Enemy>();    
        private Random random = new Random();
        private int contadorSpawn = 0;

        private int pontos = 0;
        private List<Estrela> estrelas = new List<Estrela>();
        private bool jogoEncerrado = false;

        public Games()
        {
            InitializeComponent();
            IniciarJogo();

            label1.Text = "0";

            Shown += (sender, e) =>
            {
                Musica.Tocar("gameMusica.mp3");
            };
        }

        private void IniciarJogo()
        {
            jogador = new Player();
            jogador.Location = new Point(50, 340); // largura, altura
            Controls.Add(jogador);

            KeyPreview = true;
            KeyDown += Games_KeyDown;
        }

        private void Games_KeyDown(object sender, KeyEventArgs e)
        {
            jogador.Mover(e.KeyCode, ClientSize.Width, ClientSize.Height);

            if (e.KeyCode == Keys.E)
            {
                Bullet disparo = jogador.Atirar();
                Controls.Add(disparo);
                disparo.BringToFront(); // garante que a maçã apareça na frente
            }
        }

        private void CriarInimigo()
        {
            int x = ClientSize.Width;
            int y = random.Next(0, ClientSize.Height - 100);

            Enemy inimigo;

            if (random.Next(0,100) <30)
            {
                inimigo = new EnemyRapido(x, y);
            }
            else
            {
                inimigo = new Enemy(x, y);
            }

            inimigos.Add(inimigo);
            Controls.Add(inimigo);
        }

        private void RemoverInimigo(Enemy inimigo)
        {
            Controls.Remove(inimigo);
            inimigos.Remove(inimigo);
            inimigo.Dispose();
        }

        private void RemoverBala(Bullet bala)
        {
            Controls.Remove(bala);
            jogador.Balas.Remove(bala);
            bala.Dispose();
        }   
        private void timer1_Tick(object sender, EventArgs e)
        {

            if (jogoEncerrado)
            {
                return;
            }

            for (int i = jogador.Balas.Count - 1; i >= 0; i--)
            {
                Bullet disparo = jogador.Balas[i];
                disparo.Mover();

                if (disparo.SaiuDaTela())
                {
                    RemoverBala(disparo);
                }
            }

            contadorSpawn++;
            if (contadorSpawn >= 50)
            {
                CriarInimigo();
                contadorSpawn = 0;
            }

            for (int i = inimigos.Count - 1; i >= 0; i--)
            {
                Enemy inimigo = inimigos[i];
                inimigo.Mover();

                if (inimigo.SaiuDaTela())
                {
                    RemoverInimigo(inimigo);
                    continue;
                }

                for(int j = jogador.Balas.Count -1; j >= 0; j--)
                {
                    Bullet disparo = jogador.Balas[j];
                    if (disparo.Bounds.IntersectsWith(inimigo.Bounds))
                    {
                        inimigo.ReceberDano();
                        RemoverBala(disparo);
                        break;
                    }
                }

                if (inimigo.EstaMorto())
                {
                    RemoverInimigo(inimigo);

                    AdicionarPonto();

                    continue;
                }

                if (inimigo.Bounds.IntersectsWith(jogador.Bounds))
                {
                    jogador.Vida--;
                    RemoverInimigo(inimigo);

                    if (jogador.Vida <= 0)
                    {
                        FinalizarJogo(false);
                        return;
                    }
                }
            }

            VerificarVitoria();

        }

        private void AdicionarPonto()
        {
            pontos++;

            label1.Text = pontos.ToString();

            if (pontos % 25 == 0)
            {
                CriarEstrela();
            }
        }

        private void CriarEstrela()
        {
            int tamanho = 70;

            int maxX = Math.Max(0, ClientSize.Width - tamanho);
            int maxY = Math.Max(0, ClientSize.Height - tamanho);

            int minY = Math.Min(110, maxY);

            int x;
            int y;

            int tentativas = 0;

            Rectangle area;

            do
            {
                x = random.Next(0, maxX + 1);
                y = random.Next(minY, maxY + 1);

                area = new Rectangle(x, y, tamanho, tamanho);

                tentativas++;

            } while (area.IntersectsWith(jogador.Bounds)
                     && tentativas < 50);

            Estrela estrela = new Estrela(x, y);

            estrelas.Add(estrela);

            Controls.Add(estrela);

            estrela.BringToFront();
        }

        private void FinalizarJogo(bool venceu)
        {
            if (jogoEncerrado)
            {
                return;
            }

            jogoEncerrado = true;

            timer1.Stop();

            if (venceu)
            {
                Program.AbrirTela(new Vitoria(pontos));
            }
            else
            {
                Program.AbrirTela(new GameOver2());
            }
        }

        private void VerificarVitoria()
        {
            foreach (Estrela estrela in estrelas)
            {
                if (jogador.Bounds.IntersectsWith(estrela.Bounds))
                {
                    FinalizarJogo(true);
                    return;
                }
            }
        }
    }
}