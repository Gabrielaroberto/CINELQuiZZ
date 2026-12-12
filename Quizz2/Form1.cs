using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Quizz2
{
    public partial class Form1 : Form
    {
        private class Opcao
        {
            public string Texto;
            public bool Certa;
        }

        
        private const int PerguntasPorNivel = 5;
        private const int AcertosParaSubir = 4;
        private const int TotalNiveis = 3;
        private const string TemaMix = "Mix (todos os temas)";

        private static readonly Random _rnd = new Random();
        private static readonly Color CorBotao = Color.FromArgb(52, 73, 128);

        // dados 
        private readonly List<Pergunta> _banco;
        private readonly HighscoreRepositorio _highscores =
            new HighscoreRepositorio(Path.Combine(Application.StartupPath, "highscores.xml"));

        // botões de resposta 
        private Button[] btns;

        // estado do jogo
        private string _tema, _nome;
        private int _nivel, _indice, _certasNivel, _certasTotal;
        private List<Pergunta> _perguntasNivel;
        private Pergunta _atual;
        private List<Opcao> _opcoes;
        private readonly Stopwatch _cron = new Stopwatch();

        public Form1()
        {
            InitializeComponent();   

            btnJogar.Click += btnJogar_Click;
            btnHighscores.Click += btnHighscores_Click;
            btnSair.Click += btnSair_Click;
            btnResp1.Click += btnResposta_Click;
            btnResp2.Click += btnResposta_Click;
            btnResp3.Click += btnResposta_Click;
            btnResp4.Click += btnResposta_Click;
            tRelogio.Tick += tRelogio_Tick;
            tProxima.Tick += tProxima_Tick;


            btnVoltar.Click += btnVoltar_Click;
            btns = new Button[] { btnResp1, btnResp2, btnResp3, btnResp4 };

            // carregar perguntas logo no início
            try
            {
                _banco = PerguntasRepositorio.Carregar(Path.Combine(Application.StartupPath, "perguntas.xml"));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível carregar perguntas.xml:\n" + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _banco = new List<Pergunta>();
            }

            // temas lidos do XML 
            foreach (string t in _banco.Select(p => p.Tema).Distinct().OrderBy(t => t))
                cmbTema.Items.Add(t);
            cmbTema.Items.Add(TemaMix);
            cmbTema.SelectedIndex = cmbTema.Items.Count - 1;


            // filtro dos highscores: Todos + temas do XML + Mix
            cmbFiltro.Items.Add("Todos");
            foreach (string t in _banco.Select(p => p.Tema).Distinct().OrderBy(t => t))
                cmbFiltro.Items.Add(t);
            cmbFiltro.Items.Add("Mix");
            cmbFiltro.SelectedIndex = 0;
            cmbFiltro.SelectedIndexChanged += cmbFiltro_SelectedIndexChanged;

            pJogo.Visible = false;
            pMenu.Visible = true;
            pHighscores.Visible = false;
        }

        //  Eventos dos botões do pMenu

        private void btnJogar_Click(object sender, EventArgs e)
        {
            IniciarJogo();
        }

        private void btnHighscores_Click(object sender, EventArgs e)
        {
            MostrarHighscores();
        }

        private void MostrarHighscores()
        {
            PreencherHighscores();
            pMenu.Visible = false;
            pJogo.Visible = false;
            pHighscores.Visible = true;
        }

        private void PreencherHighscores()
        {
            lvHighscores.Items.Clear();
            string filtro = cmbFiltro.Text;

            IEnumerable<Highscore> lista = HighscoreRepositorio.Ordenar(
                _highscores.Carregar().Where(h => filtro == "Todos" || h.Tema == filtro)).Take(10);

            int pos = 1;
            foreach (Highscore h in lista)
            {
                ListViewItem item = new ListViewItem(pos.ToString());
                item.SubItems.Add(h.Nome);
                item.SubItems.Add(h.Tema);
                item.SubItems.Add(h.Certas.ToString());
                item.SubItems.Add(TimeSpan.FromSeconds(h.Segundos).ToString(@"mm\:ss"));
                item.SubItems.Add(h.Data.ToString("dd/MM/yyyy HH:mm"));

                lvHighscores.Items.Add(item);
                pos++;
            }
        }

        private void cmbFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            PreencherHighscores();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            pHighscores.Visible = false;
            pMenu.Visible = true;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        //  Eventos dos temporizadores

        private void tRelogio_Tick(object sender, EventArgs e)
        {
            lblTempo.Text = _cron.Elapsed.ToString(@"mm\:ss");
        }

        private void tProxima_Tick(object sender, EventArgs e)
        {
            tProxima.Stop();
            AvancarPergunta();
        }

        //  Lógica do jogo

        private void IniciarJogo()
        {
            if (_banco.Count == 0)
            {
                MessageBox.Show("Não há perguntas carregadas.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _nome = string.IsNullOrWhiteSpace(txtNome.Text) ? "Anónimo" : txtNome.Text.Trim();
            _tema = cmbTema.Text == TemaMix ? "Mix" : cmbTema.Text;
            _nivel = 1;
            _certasTotal = 0;

            _cron.Restart();
            tRelogio.Start();

            pMenu.Visible = false;
            pJogo.Visible = true;
            CarregarNivel();
        }

        private void CarregarNivel()
        {
            // 5 perguntas aleatórias do nível atual (e do tema escolhido)
            _perguntasNivel = _banco
                .Where(p => p.Nivel == _nivel && (_tema == "Mix" || p.Tema == _tema))
                .OrderBy(p => _rnd.Next())
                .Take(PerguntasPorNivel)
                .ToList();

            if (_perguntasNivel.Count == 0)
            {
                MessageBox.Show("Não existem perguntas para o nível " + _nivel + ".", "Erro");
                TerminarJogo(false);
                return;
            }

            _indice = 0;
            _certasNivel = 0;
            barra.Maximum = _perguntasNivel.Count;
            MostrarPergunta();
        }

        private void MostrarPergunta()
        {
            _atual = _perguntasNivel[_indice];
            barra.Value = _indice;
            lblFeedback.Text = "";
            lblPergunta.Text = _atual.Texto;
            AtualizarInfo();

            // baralhar as respostas
            _opcoes = new List<Opcao>();
            for (int i = 0; i < _atual.Respostas.Count; i++)
                _opcoes.Add(new Opcao { Texto = _atual.Respostas[i], Certa = (i == _atual.IndiceCorreto) });
            _opcoes = _opcoes.OrderBy(o => _rnd.Next()).ToList();

            for (int i = 0; i < btns.Length; i++)
            {
                bool existe = i < _opcoes.Count;
                btns[i].Visible = existe;
                btns[i].Enabled = true;
                btns[i].BackColor = CorBotao;
                if (existe) btns[i].Text = (char)('A' + i) + ")  " + _opcoes[i].Texto;
            }
        }

        private void btnResposta_Click(object sender, EventArgs e)
        {
            int i = Array.IndexOf(btns, (Button)sender);

            foreach (Button b in btns) b.Enabled = false;   // evita cliques duplos

            if (_opcoes[i].Certa)
            {
                _certasNivel++;
                _certasTotal++;
                lblFeedback.Text = "✔ Resposta certa!";
                lblFeedback.ForeColor = Color.LightGreen;
            }
            else
            {
                lblFeedback.Text = "✘ Errado! Resposta certa: " + _atual.RespostaCorreta;
                lblFeedback.ForeColor = Color.Salmon;
            }

            // Certo verde e errada vermelho
            for (int k = 0; k < _opcoes.Count; k++)
            {
                if (_opcoes[k].Certa) btns[k].BackColor = Color.SeaGreen;
                else if (k == i) btns[k].BackColor = Color.IndianRed;
            }
            AtualizarInfo();
            tProxima.Start();
        }

        private void AvancarPergunta()
        {
            _indice++;
            if (_indice < _perguntasNivel.Count)
            {
                MostrarPergunta();
                return;
            }

            // fim do nível
            barra.Value = barra.Maximum;
            if (_certasNivel >= AcertosParaSubir)
            {
                if (_nivel == TotalNiveis)
                {
                    TerminarJogo(true);
                    return;
                }
                MessageBox.Show("Acertaste " + _certasNivel + "/" + _perguntasNivel.Count +
                    "!\nPassas para o nível " + (_nivel + 1) + ".",
                    "Nível " + _nivel + " concluído", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _nivel++;
                CarregarNivel();
            }
            else
            {
                TerminarJogo(false);
            }
        }

        private void TerminarJogo(bool venceu)
        {
            _cron.Stop();
            tRelogio.Stop();
            tProxima.Stop();

            int seg = (int)_cron.Elapsed.TotalSeconds;
            string tempo = TimeSpan.FromSeconds(seg).ToString(@"mm\:ss");

            string msg = venceu
                ? "PARABÉNS! Completaste os 3 níveis!"
                : "Fim de jogo! Precisavas de " + AcertosParaSubir + " certas para passar de nível.";
            msg += "\n\nRespostas certas: " + _certasTotal + "\nTempo: " + tempo + "\nTema: " + _tema;

            if (_certasTotal > 0)
            {
                _highscores.Adicionar(new Highscore
                {
                    Nome = _nome,
                    Tema = _tema,
                    Certas = _certasTotal,
                    Segundos = seg,
                    Data = DateTime.Now
                });
                msg += "\n\nResultado guardado nos highscores.";
            }

            MessageBox.Show(msg, "CINELQuiZ", MessageBoxButtons.OK,
                venceu ? MessageBoxIcon.Information : MessageBoxIcon.None);

            pJogo.Visible = false;
            pMenu.Visible = true;
            MostrarHighscores();
        }

        // mostra o progresso do jogo 

        private void AtualizarInfo()
        {
            lblInfo.Text = "Nível " + _nivel + "/" + TotalNiveis +
                           "   |   Pergunta " + (_indice + 1) + "/" + _perguntasNivel.Count +
                           "   |   Certas: " + _certasNivel + "   |   Total: " + _certasTotal;
        }
    }
}