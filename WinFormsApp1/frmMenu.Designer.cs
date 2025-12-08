namespace WinFormsApp1
{
    partial class frmMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pneMenu = new Panel();
            btnCaixa = new Button();
            btnPedido = new Button();
            btnAutor = new Button();
            btnEditora = new Button();
            btnCategoria = new Button();
            btnLivro = new Button();
            btnFone = new Button();
            btnCliente = new Button();
            btnFunc = new Button();
            pneLogo = new Panel();
            livrariaAlt = new Label();
            fundo = new Panel();
            pictureBox1 = new PictureBox();
            frmFuncionario1 = new frmFuncionario();
            pneMenu.SuspendLayout();
            pneLogo.SuspendLayout();
            fundo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pneMenu
            // 
            pneMenu.BackColor = Color.LightCoral;
            pneMenu.Controls.Add(btnCaixa);
            pneMenu.Controls.Add(btnPedido);
            pneMenu.Controls.Add(btnAutor);
            pneMenu.Controls.Add(btnEditora);
            pneMenu.Controls.Add(btnCategoria);
            pneMenu.Controls.Add(btnLivro);
            pneMenu.Controls.Add(btnFone);
            pneMenu.Controls.Add(btnCliente);
            pneMenu.Controls.Add(btnFunc);
            pneMenu.Controls.Add(pneLogo);
            pneMenu.Dock = DockStyle.Left;
            pneMenu.Location = new Point(0, 0);
            pneMenu.Name = "pneMenu";
            pneMenu.Size = new Size(220, 548);
            pneMenu.TabIndex = 0;
            // 
            // btnCaixa
            // 
            btnCaixa.Dock = DockStyle.Top;
            btnCaixa.FlatAppearance.BorderSize = 0;
            btnCaixa.FlatStyle = FlatStyle.Flat;
            btnCaixa.Font = new Font("Stencil", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCaixa.Location = new Point(0, 445);
            btnCaixa.Name = "btnCaixa";
            btnCaixa.Size = new Size(220, 40);
            btnCaixa.TabIndex = 9;
            btnCaixa.Text = "Caixa";
            btnCaixa.UseVisualStyleBackColor = true;
            // 
            // btnPedido
            // 
            btnPedido.Dock = DockStyle.Top;
            btnPedido.FlatAppearance.BorderSize = 0;
            btnPedido.FlatStyle = FlatStyle.Flat;
            btnPedido.Font = new Font("Stencil", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPedido.Location = new Point(0, 405);
            btnPedido.Name = "btnPedido";
            btnPedido.Size = new Size(220, 40);
            btnPedido.TabIndex = 8;
            btnPedido.Text = "Pedidos";
            btnPedido.UseVisualStyleBackColor = true;
            // 
            // btnAutor
            // 
            btnAutor.Dock = DockStyle.Top;
            btnAutor.FlatAppearance.BorderSize = 0;
            btnAutor.FlatStyle = FlatStyle.Flat;
            btnAutor.Font = new Font("Stencil", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAutor.Location = new Point(0, 365);
            btnAutor.Name = "btnAutor";
            btnAutor.Size = new Size(220, 40);
            btnAutor.TabIndex = 7;
            btnAutor.Text = "Autores";
            btnAutor.UseVisualStyleBackColor = true;
            // 
            // btnEditora
            // 
            btnEditora.Dock = DockStyle.Top;
            btnEditora.FlatAppearance.BorderSize = 0;
            btnEditora.FlatStyle = FlatStyle.Flat;
            btnEditora.Font = new Font("Stencil", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEditora.Location = new Point(0, 325);
            btnEditora.Name = "btnEditora";
            btnEditora.Size = new Size(220, 40);
            btnEditora.TabIndex = 6;
            btnEditora.Text = "Editora";
            btnEditora.UseVisualStyleBackColor = true;
            // 
            // btnCategoria
            // 
            btnCategoria.Dock = DockStyle.Top;
            btnCategoria.FlatAppearance.BorderSize = 0;
            btnCategoria.FlatStyle = FlatStyle.Flat;
            btnCategoria.Font = new Font("Stencil", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCategoria.Location = new Point(0, 285);
            btnCategoria.Name = "btnCategoria";
            btnCategoria.Size = new Size(220, 40);
            btnCategoria.TabIndex = 5;
            btnCategoria.Text = "Categoria";
            btnCategoria.UseVisualStyleBackColor = true;
            // 
            // btnLivro
            // 
            btnLivro.Dock = DockStyle.Top;
            btnLivro.FlatAppearance.BorderSize = 0;
            btnLivro.FlatStyle = FlatStyle.Flat;
            btnLivro.Font = new Font("Stencil", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLivro.Location = new Point(0, 245);
            btnLivro.Name = "btnLivro";
            btnLivro.Size = new Size(220, 40);
            btnLivro.TabIndex = 4;
            btnLivro.Text = "Livros";
            btnLivro.UseVisualStyleBackColor = true;
            // 
            // btnFone
            // 
            btnFone.Dock = DockStyle.Top;
            btnFone.FlatAppearance.BorderSize = 0;
            btnFone.FlatStyle = FlatStyle.Flat;
            btnFone.Font = new Font("Stencil", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFone.Location = new Point(0, 205);
            btnFone.Name = "btnFone";
            btnFone.Size = new Size(220, 40);
            btnFone.TabIndex = 3;
            btnFone.Text = "Telefones";
            btnFone.UseVisualStyleBackColor = true;
            // 
            // btnCliente
            // 
            btnCliente.Dock = DockStyle.Top;
            btnCliente.FlatAppearance.BorderSize = 0;
            btnCliente.FlatStyle = FlatStyle.Flat;
            btnCliente.Font = new Font("Stencil", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCliente.Location = new Point(0, 165);
            btnCliente.Name = "btnCliente";
            btnCliente.Size = new Size(220, 40);
            btnCliente.TabIndex = 2;
            btnCliente.Text = "Cliente";
            btnCliente.UseVisualStyleBackColor = true;
            // 
            // btnFunc
            // 
            btnFunc.Dock = DockStyle.Top;
            btnFunc.FlatAppearance.BorderSize = 0;
            btnFunc.FlatStyle = FlatStyle.Flat;
            btnFunc.Font = new Font("Stencil", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFunc.Location = new Point(0, 125);
            btnFunc.Name = "btnFunc";
            btnFunc.Size = new Size(220, 40);
            btnFunc.TabIndex = 1;
            btnFunc.Text = "Funcionário";
            btnFunc.UseVisualStyleBackColor = true;
            btnFunc.Click += button1_Click;
            // 
            // pneLogo
            // 
            pneLogo.BackColor = SystemColors.ActiveCaptionText;
            pneLogo.Controls.Add(livrariaAlt);
            pneLogo.Dock = DockStyle.Top;
            pneLogo.Location = new Point(0, 0);
            pneLogo.Name = "pneLogo";
            pneLogo.Size = new Size(220, 125);
            pneLogo.TabIndex = 0;
            // 
            // livrariaAlt
            // 
            livrariaAlt.AutoSize = true;
            livrariaAlt.BackColor = Color.FromArgb(255, 128, 128);
            livrariaAlt.Font = new Font("Showcard Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            livrariaAlt.ForeColor = SystemColors.ControlText;
            livrariaAlt.Location = new Point(12, 59);
            livrariaAlt.Name = "livrariaAlt";
            livrariaAlt.Size = new Size(197, 21);
            livrariaAlt.TabIndex = 1;
            livrariaAlt.Text = "Livraria Alternativa";
            // 
            // fundo
            // 
            fundo.BackColor = SystemColors.ActiveCaptionText;
            fundo.Controls.Add(frmFuncionario1);
            fundo.Controls.Add(pictureBox1);
            fundo.Location = new Point(222, 0);
            fundo.Name = "fundo";
            fundo.Size = new Size(902, 596);
            fundo.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ButtonFace;
            pictureBox1.Image = Properties.Resources.reading_book;
            pictureBox1.InitialImage = Properties.Resources.reading_book;
            pictureBox1.Location = new Point(184, 99);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(532, 346);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // frmFuncionario1
            // 
            frmFuncionario1.BackColor = SystemColors.Info;
            frmFuncionario1.Location = new Point(0, 0);
            frmFuncionario1.Name = "frmFuncionario1";
            frmFuncionario1.Size = new Size(899, 548);
            frmFuncionario1.TabIndex = 1;
            // 
            // frmMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1122, 548);
            Controls.Add(fundo);
            Controls.Add(pneMenu);
            Name = "frmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmMenu";
            pneMenu.ResumeLayout(false);
            pneLogo.ResumeLayout(false);
            pneLogo.PerformLayout();
            fundo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pneMenu;
        private Panel pneLogo;
        private Button btnFunc;
        private Button btnCaixa;
        private Button btnPedido;
        private Button btnAutor;
        private Button btnEditora;
        private Button btnCategoria;
        private Button btnLivro;
        private Button btnFone;
        private Button btnCliente;
        private Label livrariaAlt;
        private Panel fundo;
        private PictureBox pictureBox1;
        private frmFuncionario frmFuncionario1;
    }
}