namespace Quizz2
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pMenu = new System.Windows.Forms.Panel();
            this.btnSair = new System.Windows.Forms.Button();
            this.btnHighscores = new System.Windows.Forms.Button();
            this.btnJogar = new System.Windows.Forms.Button();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.cmbTema = new System.Windows.Forms.ComboBox();
            this.lblTema = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblNome = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pJogo = new System.Windows.Forms.Panel();
            this.lblFeedback = new System.Windows.Forms.Label();
            this.btnResp4 = new System.Windows.Forms.Button();
            this.btnResp3 = new System.Windows.Forms.Button();
            this.btnResp2 = new System.Windows.Forms.Button();
            this.btnResp1 = new System.Windows.Forms.Button();
            this.lblPergunta = new System.Windows.Forms.Label();
            this.barra = new System.Windows.Forms.ProgressBar();
            this.lblTempo = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.tRelogio = new System.Windows.Forms.Timer(this.components);
            this.tProxima = new System.Windows.Forms.Timer(this.components);
            this.pHighscores = new System.Windows.Forms.Panel();
            this.lblHsTitulo = new System.Windows.Forms.Label();
            this.lblHsTema = new System.Windows.Forms.Label();
            this.cmbFiltro = new System.Windows.Forms.ComboBox();
            this.lvHighscores = new System.Windows.Forms.ListView();
            this.btnVoltar = new System.Windows.Forms.Button();
            this.colPos = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNome = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTema = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colCertas = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTempo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colData = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pMenu.SuspendLayout();
            this.pJogo.SuspendLayout();
            this.pHighscores.SuspendLayout();
            this.SuspendLayout();
            // 
            // pMenu
            // 
            this.pMenu.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pMenu.BackgroundImage")));
            this.pMenu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pMenu.Controls.Add(this.btnSair);
            this.pMenu.Controls.Add(this.btnHighscores);
            this.pMenu.Controls.Add(this.btnJogar);
            this.pMenu.Controls.Add(this.lblSubtitulo);
            this.pMenu.Controls.Add(this.cmbTema);
            this.pMenu.Controls.Add(this.lblTema);
            this.pMenu.Controls.Add(this.txtNome);
            this.pMenu.Controls.Add(this.lblNome);
            this.pMenu.Controls.Add(this.lblTitulo);
            this.pMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pMenu.Location = new System.Drawing.Point(0, 0);
            this.pMenu.Name = "pMenu";
            this.pMenu.Size = new System.Drawing.Size(890, 551);
            this.pMenu.TabIndex = 0;
            // 
            // btnSair
            // 
            this.btnSair.BackColor = System.Drawing.Color.MediumVioletRed;
            this.btnSair.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSair.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSair.ForeColor = System.Drawing.Color.White;
            this.btnSair.Location = new System.Drawing.Point(395, 400);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(165, 45);
            this.btnSair.TabIndex = 8;
            this.btnSair.Text = "SAIR";
            this.btnSair.UseVisualStyleBackColor = false;
            // 
            // btnHighscores
            // 
            this.btnHighscores.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnHighscores.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHighscores.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHighscores.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHighscores.ForeColor = System.Drawing.Color.White;
            this.btnHighscores.Location = new System.Drawing.Point(220, 400);
            this.btnHighscores.Name = "btnHighscores";
            this.btnHighscores.Size = new System.Drawing.Size(165, 45);
            this.btnHighscores.TabIndex = 7;
            this.btnHighscores.Text = "HIGHSCORES";
            this.btnHighscores.UseVisualStyleBackColor = false;
            // 
            // btnJogar
            // 
            this.btnJogar.BackColor = System.Drawing.Color.DarkViolet;
            this.btnJogar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnJogar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJogar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJogar.ForeColor = System.Drawing.Color.White;
            this.btnJogar.Location = new System.Drawing.Point(220, 340);
            this.btnJogar.Name = "btnJogar";
            this.btnJogar.Size = new System.Drawing.Size(340, 50);
            this.btnJogar.TabIndex = 6;
            this.btnJogar.Text = "JOGAR";
            this.btnJogar.UseVisualStyleBackColor = false;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 13.875F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.Gold;
            this.lblSubtitulo.Location = new System.Drawing.Point(0, 100);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(780, 30);
            this.lblSubtitulo.TabIndex = 5;
            this.lblSubtitulo.Text = "Jogo da sabedoria";
            this.lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmbTema
            // 
            this.cmbTema.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTema.Font = new System.Drawing.Font("Segoe UI", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTema.FormattingEnabled = true;
            this.cmbTema.Location = new System.Drawing.Point(330, 232);
            this.cmbTema.Name = "cmbTema";
            this.cmbTema.Size = new System.Drawing.Size(340, 58);
            this.cmbTema.TabIndex = 4;
            // 
            // lblTema
            // 
            this.lblTema.AutoSize = true;
            this.lblTema.BackColor = System.Drawing.Color.Transparent;
            this.lblTema.Font = new System.Drawing.Font("Segoe UI", 10.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTema.ForeColor = System.Drawing.Color.White;
            this.lblTema.Location = new System.Drawing.Point(195, 243);
            this.lblTema.Name = "lblTema";
            this.lblTema.Size = new System.Drawing.Size(98, 40);
            this.lblTema.TabIndex = 3;
            this.lblTema.Text = "Tema:";
            // 
            // txtNome
            // 
            this.txtNome.Font = new System.Drawing.Font("Segoe UI", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNome.Location = new System.Drawing.Point(330, 175);
            this.txtNome.MaxLength = 20;
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(340, 57);
            this.txtNome.TabIndex = 2;
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.BackColor = System.Drawing.Color.Transparent;
            this.lblNome.Font = new System.Drawing.Font("Segoe UI", 10.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNome.ForeColor = System.Drawing.Color.White;
            this.lblNome.Location = new System.Drawing.Point(143, 175);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(187, 40);
            this.lblNome.TabIndex = 1;
            this.lblNome.Text = "O teu nome:";
            // 
            // lblTitulo
            // 
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(0, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(780, 80);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "CINELQuiZZ";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pJogo
            // 
            this.pJogo.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pJogo.BackgroundImage")));
            this.pJogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pJogo.Controls.Add(this.lblFeedback);
            this.pJogo.Controls.Add(this.btnResp4);
            this.pJogo.Controls.Add(this.btnResp3);
            this.pJogo.Controls.Add(this.btnResp2);
            this.pJogo.Controls.Add(this.btnResp1);
            this.pJogo.Controls.Add(this.lblPergunta);
            this.pJogo.Controls.Add(this.barra);
            this.pJogo.Controls.Add(this.lblTempo);
            this.pJogo.Controls.Add(this.lblInfo);
            this.pJogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pJogo.Location = new System.Drawing.Point(0, 0);
            this.pJogo.Name = "pJogo";
            this.pJogo.Size = new System.Drawing.Size(890, 551);
            this.pJogo.TabIndex = 1;
            // 
            // lblFeedback
            // 
            this.lblFeedback.BackColor = System.Drawing.Color.Transparent;
            this.lblFeedback.Font = new System.Drawing.Font("Segoe UI", 13.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFeedback.ForeColor = System.Drawing.Color.White;
            this.lblFeedback.Location = new System.Drawing.Point(30, 446);
            this.lblFeedback.Name = "lblFeedback";
            this.lblFeedback.Size = new System.Drawing.Size(720, 40);
            this.lblFeedback.TabIndex = 8;
            this.lblFeedback.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnResp4
            // 
            this.btnResp4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(128)))));
            this.btnResp4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResp4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResp4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResp4.ForeColor = System.Drawing.Color.White;
            this.btnResp4.Location = new System.Drawing.Point(60, 391);
            this.btnResp4.Name = "btnResp4";
            this.btnResp4.Size = new System.Drawing.Size(660, 52);
            this.btnResp4.TabIndex = 7;
            this.btnResp4.Text = "D)";
            this.btnResp4.UseVisualStyleBackColor = false;
            // 
            // btnResp3
            // 
            this.btnResp3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(128)))));
            this.btnResp3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResp3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResp3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResp3.ForeColor = System.Drawing.Color.White;
            this.btnResp3.Location = new System.Drawing.Point(60, 329);
            this.btnResp3.Name = "btnResp3";
            this.btnResp3.Size = new System.Drawing.Size(660, 52);
            this.btnResp3.TabIndex = 6;
            this.btnResp3.Text = "C)";
            this.btnResp3.UseVisualStyleBackColor = false;
            // 
            // btnResp2
            // 
            this.btnResp2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(128)))));
            this.btnResp2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResp2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResp2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResp2.ForeColor = System.Drawing.Color.White;
            this.btnResp2.Location = new System.Drawing.Point(60, 267);
            this.btnResp2.Name = "btnResp2";
            this.btnResp2.Size = new System.Drawing.Size(660, 52);
            this.btnResp2.TabIndex = 5;
            this.btnResp2.Text = "B)";
            this.btnResp2.UseVisualStyleBackColor = false;
            // 
            // btnResp1
            // 
            this.btnResp1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(128)))));
            this.btnResp1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResp1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResp1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResp1.ForeColor = System.Drawing.Color.White;
            this.btnResp1.Location = new System.Drawing.Point(60, 205);
            this.btnResp1.Name = "btnResp1";
            this.btnResp1.Size = new System.Drawing.Size(660, 52);
            this.btnResp1.TabIndex = 4;
            this.btnResp1.Text = "A)";
            this.btnResp1.UseVisualStyleBackColor = false;
            // 
            // lblPergunta
            // 
            this.lblPergunta.BackColor = System.Drawing.Color.Transparent;
            this.lblPergunta.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPergunta.ForeColor = System.Drawing.Color.White;
            this.lblPergunta.Location = new System.Drawing.Point(30, 80);
            this.lblPergunta.Name = "lblPergunta";
            this.lblPergunta.Size = new System.Drawing.Size(720, 110);
            this.lblPergunta.TabIndex = 3;
            this.lblPergunta.Text = "Pergunta";
            this.lblPergunta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // barra
            // 
            this.barra.Location = new System.Drawing.Point(30, 52);
            this.barra.Name = "barra";
            this.barra.Size = new System.Drawing.Size(720, 12);
            this.barra.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.barra.TabIndex = 2;
            // 
            // lblTempo
            // 
            this.lblTempo.BackColor = System.Drawing.Color.Transparent;
            this.lblTempo.Font = new System.Drawing.Font("Segoe UI", 13.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTempo.ForeColor = System.Drawing.Color.Gold;
            this.lblTempo.Location = new System.Drawing.Point(560, 15);
            this.lblTempo.Name = "lblTempo";
            this.lblTempo.Size = new System.Drawing.Size(190, 30);
            this.lblTempo.TabIndex = 1;
            this.lblTempo.Text = "00:00";
            this.lblTempo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblInfo
            // 
            this.lblInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 13.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.ForeColor = System.Drawing.Color.White;
            this.lblInfo.Location = new System.Drawing.Point(30, 15);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(520, 30);
            this.lblInfo.TabIndex = 0;
            this.lblInfo.Text = "Nível 1/3";
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tRelogio
            // 
            this.tRelogio.Interval = 250;
            // 
            // tProxima
            // 
            this.tProxima.Interval = 1200;
            // 
            // pHighscores
            // 
            this.pHighscores.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pHighscores.BackgroundImage")));
            this.pHighscores.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pHighscores.Controls.Add(this.btnVoltar);
            this.pHighscores.Controls.Add(this.lvHighscores);
            this.pHighscores.Controls.Add(this.cmbFiltro);
            this.pHighscores.Controls.Add(this.lblHsTema);
            this.pHighscores.Controls.Add(this.lblHsTitulo);
            this.pHighscores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pHighscores.Location = new System.Drawing.Point(0, 0);
            this.pHighscores.Name = "pHighscores";
            this.pHighscores.Size = new System.Drawing.Size(890, 551);
            this.pHighscores.TabIndex = 9;
            // 
            // lblHsTitulo
            // 
            this.lblHsTitulo.AutoSize = true;
            this.lblHsTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblHsTitulo.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHsTitulo.ForeColor = System.Drawing.Color.Gold;
            this.lblHsTitulo.Location = new System.Drawing.Point(220, 20);
            this.lblHsTitulo.Name = "lblHsTitulo";
            this.lblHsTitulo.Size = new System.Drawing.Size(437, 86);
            this.lblHsTitulo.TabIndex = 0;
            this.lblHsTitulo.Text = "HIGHSCORES";
            // 
            // lblHsTema
            // 
            this.lblHsTema.AutoSize = true;
            this.lblHsTema.BackColor = System.Drawing.Color.Transparent;
            this.lblHsTema.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHsTema.ForeColor = System.Drawing.Color.White;
            this.lblHsTema.Location = new System.Drawing.Point(228, 146);
            this.lblHsTema.Name = "lblHsTema";
            this.lblHsTema.Size = new System.Drawing.Size(93, 37);
            this.lblHsTema.TabIndex = 1;
            this.lblHsTema.Text = "Tema:";
            // 
            // cmbFiltro
            // 
            this.cmbFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltro.FormattingEnabled = true;
            this.cmbFiltro.Location = new System.Drawing.Point(330, 153);
            this.cmbFiltro.Name = "cmbFiltro";
            this.cmbFiltro.Size = new System.Drawing.Size(200, 33);
            this.cmbFiltro.TabIndex = 2;
            // 
            // lvHighscores
            // 
            this.lvHighscores.BackColor = System.Drawing.Color.White;
            this.lvHighscores.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colPos,
            this.colNome,
            this.colTema,
            this.colCertas,
            this.colTempo,
            this.colData});
            this.lvHighscores.ForeColor = System.Drawing.Color.Black;
            this.lvHighscores.FullRowSelect = true;
            this.lvHighscores.GridLines = true;
            this.lvHighscores.HideSelection = false;
            this.lvHighscores.Location = new System.Drawing.Point(170, 193);
            this.lvHighscores.Name = "lvHighscores";
            this.lvHighscores.Size = new System.Drawing.Size(610, 230);
            this.lvHighscores.TabIndex = 3;
            this.lvHighscores.UseCompatibleStateImageBehavior = false;
            this.lvHighscores.View = System.Windows.Forms.View.Details;
            // 
            // btnVoltar
            // 
            this.btnVoltar.BackColor = System.Drawing.Color.MediumVioletRed;
            this.btnVoltar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVoltar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVoltar.ForeColor = System.Drawing.Color.White;
            this.btnVoltar.Location = new System.Drawing.Point(621, 446);
            this.btnVoltar.Name = "btnVoltar";
            this.btnVoltar.Size = new System.Drawing.Size(130, 45);
            this.btnVoltar.TabIndex = 4;
            this.btnVoltar.Text = "VOLTAR";
            this.btnVoltar.UseVisualStyleBackColor = false;
            // 
            // colPos
            // 
            this.colPos.Text = "#";
            this.colPos.Width = 40;
            // 
            // colNome
            // 
            this.colNome.Text = "Nome";
            this.colNome.Width = 160;
            // 
            // colTema
            // 
            this.colTema.Text = "Tema";
            this.colTema.Width = 90;
            // 
            // colCertas
            // 
            this.colCertas.Text = "Certas";
            this.colCertas.Width = 70;
            // 
            // colTempo
            // 
            this.colTempo.Text = "Tempo";
            this.colTempo.Width = 70;
            // 
            // colData
            // 
            this.colData.Text = "Data";
            this.colData.Width = 150;
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(32)))), ((int)(((byte)(56)))));
            this.ClientSize = new System.Drawing.Size(890, 551);
            this.Controls.Add(this.pHighscores);
            this.Controls.Add(this.pMenu);
            this.Controls.Add(this.pJogo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CINELQuiZZ - Jogo do saber";
            this.pMenu.ResumeLayout(false);
            this.pMenu.PerformLayout();
            this.pJogo.ResumeLayout(false);
            this.pHighscores.ResumeLayout(false);
            this.pHighscores.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pMenu;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.ComboBox cmbTema;
        private System.Windows.Forms.Label lblTema;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnJogar;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Button btnHighscores;
        private System.Windows.Forms.Panel pJogo;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblTempo;
        private System.Windows.Forms.ProgressBar barra;
        private System.Windows.Forms.Button btnResp3;
        private System.Windows.Forms.Button btnResp2;
        private System.Windows.Forms.Button btnResp1;
        private System.Windows.Forms.Label lblPergunta;
        private System.Windows.Forms.Label lblFeedback;
        private System.Windows.Forms.Button btnResp4;
        private System.Windows.Forms.Timer tRelogio;
        private System.Windows.Forms.Timer tProxima;
        private System.Windows.Forms.Panel pHighscores;
        private System.Windows.Forms.Label lblHsTema;
        private System.Windows.Forms.Label lblHsTitulo;
        private System.Windows.Forms.Button btnVoltar;
        private System.Windows.Forms.ListView lvHighscores;
        private System.Windows.Forms.ComboBox cmbFiltro;
        private System.Windows.Forms.ColumnHeader colPos;
        private System.Windows.Forms.ColumnHeader colNome;
        private System.Windows.Forms.ColumnHeader colTema;
        private System.Windows.Forms.ColumnHeader colCertas;
        private System.Windows.Forms.ColumnHeader colTempo;
        private System.Windows.Forms.ColumnHeader colData;
    }
}

