using System;
using System.Drawing;
using System.Windows.Forms;

namespace Backlog_Gamer
{
    public partial class FormCadastro : Form
    {
        private readonly JogoRepositorio repo = new JogoRepositorio();

        public FormCadastro()
        {
            InitializeComponent();

            // Ao sair do campo Código, busca o jogo e preenche a tela.
            nudCodigo.Leave += nudCodigo_Leave;

            // Liga os botões aos métodos. 
            btnSalvar.Click -= btnSalvar_Click;
            btnSalvar.Click += btnSalvar_Click;
            btnExcluir.Click -= btnExcluir_Click;
            btnExcluir.Click += btnExcluir_Click;
            btnNovo.Click -= btnNovo_Click;
            btnNovo.Click += btnNovo_Click;

            // Limites dos campos.
            txtTitulo.MaxLength = Jogo.TituloMaximo;
            nudNota.Maximum = 10;
            nudHoras.Maximum = 9999;               
            dtpAquisicao.MaxDate = DateTime.Today; // não aceita data futura

            pnlCampos.BackColor = Color.FromArgb(180, 8, 12, 32); // 180 = opacidade
            this.DoubleBuffered = true;                           // evita piscar

            EstilizarBotao(btnSalvar, Color.FromArgb(70, 130, 90));   // verde
            EstilizarBotao(btnExcluir, Color.FromArgb(190, 60, 60));  // vermelho
            EstilizarBotao(btnNovo, Color.FromArgb(90, 100, 150));    // azul-acinzentado
        }

        private void FormCadastro_Load(object sender, EventArgs e)
        {
            cboPlataforma.DataSource = Enum.GetValues(typeof(Plataforma));
            cboGenero.DataSource = Enum.GetValues(typeof(Genero));
        }

        private void EstilizarBotao(Button btn, Color cor)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = cor;
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        }

        // Ao sair do campo Código, busca o jogo e preenche a tela.
        private void nudCodigo_Leave(object sender, EventArgs e)
        {
            int codigo = (int)nudCodigo.Value;
            Jogo jogo = repo.Carregar().Find(j => j.Codigo == codigo);

            if (jogo == null)
            {
                // Código novo: zera os campos para não sobrar dado do jogo anterior.
                txtTitulo.Clear();
                chkZerado.Checked = false;
                nudNota.Value = 0;
                nudHoras.Value = 0;
                return;
            }

            txtTitulo.Text = jogo.Titulo;
            cboPlataforma.SelectedItem = jogo.Plataforma;
            cboGenero.SelectedItem = jogo.Genero;
            chkZerado.Checked = jogo.Zerado;

            // Esses campos lançam erro se o valor passar do limite deles.
            nudNota.Value = Math.Min(jogo.Nota, nudNota.Maximum);
            nudHoras.Value = Math.Min(jogo.HorasJogadas, nudHoras.Maximum);
            dtpAquisicao.Value = jogo.DataAquisicao > dtpAquisicao.MaxDate
                ? dtpAquisicao.MaxDate
                : jogo.DataAquisicao;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            
            if (nudCodigo.Value <= 0)
            {
                MessageBox.Show("Informe um código maior que 0.");
                nudCodigo.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("Informe o título do jogo.");
                txtTitulo.Focus();
                return;
            }

            // O repositório grava a lista inteira: carrega, altera e salva de volta.
            var lista = repo.Carregar();
            int codigo = (int)nudCodigo.Value;
            Jogo jogo = lista.Find(j => j.Codigo == codigo);

            //cria o jogo e adiciona na lista.
            if (jogo == null)
            {
                jogo = new Jogo { Codigo = codigo };
                lista.Add(jogo);
            }

            // Copia os campos da tela para o objeto (se já existia, atualiza o da lista).
            jogo.Titulo = txtTitulo.Text.Trim();
            jogo.Plataforma = (Plataforma)cboPlataforma.SelectedItem;
            jogo.Genero = (Genero)cboGenero.SelectedItem;
            jogo.Nota = nudNota.Value;
            jogo.Zerado = chkZerado.Checked;
            jogo.DataAquisicao = dtpAquisicao.Value.Date;
            jogo.HorasJogadas = (int)nudHoras.Value;

            // As regras ficam na classe Jogo.
            string erro = jogo.Validar();
            if (erro != null)
            {
                MessageBox.Show(erro, "Dados inválidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!repo.Salvar(lista))
                return;

            MessageBox.Show("Jogo salvo com sucesso!");
            Limpar();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            var lista = repo.Carregar();
            int codigo = (int)nudCodigo.Value;
            Jogo jogo = lista.Find(j => j.Codigo == codigo);

            if (jogo == null)
            {
                MessageBox.Show("Código não encontrado.");
                return;
            }

            var resposta = MessageBox.Show(
                "Excluir o jogo \"" + jogo.Titulo + "\"?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                lista.Remove(jogo);
                if (repo.Salvar(lista))
                    Limpar();
            }
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            Limpar();
        }

        private void Limpar()
        {
            nudCodigo.Value = 0;
            txtTitulo.Clear();
            cboPlataforma.SelectedIndex = 0;
            cboGenero.SelectedIndex = 0;
            nudNota.Value = 0;
            chkZerado.Checked = false;
            dtpAquisicao.Value = DateTime.Today;
            nudHoras.Value = 0;
            nudCodigo.Focus();
        }
    }
}