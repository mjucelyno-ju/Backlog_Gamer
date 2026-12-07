using System;
using System.Drawing;
using System.Windows.Forms;

namespace Backlog_Gamer
{
    public partial class FormLogin : Form
    {
        private const string UsuarioCorreto = "admin";
        private const string SenhaCorreta = "1234";

        // Limite de tentativas: depois de 3 erros, trava por 30 segundos.
        private const int MaxTentativas = 3;
        private const int SegundosBloqueio = 30;
        private int tentativasErradas = 0;
        private int segundosRestantes;
        private string tituloOriginal;
        private readonly System.Windows.Forms.Timer timerBloqueio =
            new System.Windows.Forms.Timer { Interval = 1000 };

        private readonly Font fonteBotao = FonteHelper.ObterFonte(15.75f, FontStyle.Bold);
        private readonly Font fonteBotaoDestaque = FonteHelper.ObterFonte(18f, FontStyle.Bold);

        public FormLogin()
        {
            InitializeComponent();

            btnEntrar.Font = fonteBotao;
            Usuario.Font = FonteHelper.ObterFonte(9f);
            lblSenha.Font = FonteHelper.ObterFonte(9f);

            tituloOriginal = this.Text;
            timerBloqueio.Tick += TimerBloqueio_Tick;

            // Libera o timer e as fontes quando a janela fecha.
            this.FormClosed += (s, e) =>
            {
                timerBloqueio.Dispose();
                fonteBotao.Dispose();
                fonteBotaoDestaque.Dispose();
            };
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            txtUsuario.Focus();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string senha = txtSenha.Text;

            // Campos vazios: o cursor vai para o campo que está faltando.
            if (string.IsNullOrWhiteSpace(usuario))
            {
                MessageBox.Show("Informe o usuário.");
                txtUsuario.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(senha))
            {
                MessageBox.Show("Informe a senha.");
                txtSenha.Focus();
                return;
            }

            bool usuarioOk = string.Equals(usuario, UsuarioCorreto, StringComparison.OrdinalIgnoreCase);
            bool senhaOk = senha == SenhaCorreta;

            if (usuarioOk && senhaOk)
            {
                DialogResult = DialogResult.OK;   // fecha o form e sinaliza sucesso
                return;
            }

            // Errou: conta a tentativa e trava se passou do limite.
            tentativasErradas++;
            txtSenha.Clear();

            if (tentativasErradas >= MaxTentativas)
            {
                MessageBox.Show("Muitas tentativas incorretas. Aguarde "
                                + SegundosBloqueio + " segundos.");
                Bloquear();
                return;
            }

            MessageBox.Show("Usuário ou senha inválidos. Tentativas restantes: "
                            + (MaxTentativas - tentativasErradas) + ".");
            txtSenha.Focus();
        }

        private void Bloquear()
        {
            segundosRestantes = SegundosBloqueio;
            AtivarCampos(false);
            timerBloqueio.Start();
        }

        private void TimerBloqueio_Tick(object sender, EventArgs e)
        {
            segundosRestantes--;
            this.Text = "Aguarde " + segundosRestantes + "s";

            if (segundosRestantes <= 0)
            {
                timerBloqueio.Stop();
                this.Text = tituloOriginal;
                tentativasErradas = 0;
                AtivarCampos(true);
                txtSenha.Focus();
            }
        }

        private void AtivarCampos(bool ativo)
        {
            btnEntrar.Enabled = ativo;
            txtUsuario.Enabled = ativo;
            txtSenha.Enabled = ativo;
        }

        private void btnEntrar_MouseEnter(object sender, EventArgs e)
        {
            btnEntrar.Font = fonteBotaoDestaque;
        }

        private void btnEntrar_MouseLeave(object sender, EventArgs e)
        {
            btnEntrar.Font = fonteBotao;
        }
    }
}