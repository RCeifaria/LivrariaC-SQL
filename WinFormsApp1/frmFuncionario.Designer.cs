namespace WinFormsApp1
{
    partial class frmFuncionario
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblFunc = new Label();
            lblCod = new Label();
            lblcodnumb = new Label();
            lblLogin = new Label();
            btnLogin = new TextBox();
            btnNome = new TextBox();
            txtSenha = new TextBox();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            dgvFunc = new DataGridView();
            groupBox1 = new GroupBox();
            txtBusca = new TextBox();
            btnNovo = new Button();
            btnGravar = new Button();
            btnAlterar = new Button();
            btnRemover = new Button();
            btnCancelar = new Button();
            txtNome = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvFunc).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lblFunc
            // 
            lblFunc.AutoSize = true;
            lblFunc.Font = new Font("Goudy Stout", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFunc.Location = new Point(244, 36);
            lblFunc.Name = "lblFunc";
            lblFunc.Size = new Size(313, 31);
            lblFunc.TabIndex = 0;
            lblFunc.Text = "Funcionário";
            // 
            // lblCod
            // 
            lblCod.AutoSize = true;
            lblCod.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCod.ForeColor = SystemColors.ActiveCaption;
            lblCod.Location = new Point(114, 65);
            lblCod.Name = "lblCod";
            lblCod.Size = new Size(77, 28);
            lblCod.TabIndex = 1;
            lblCod.Text = "Código";
            lblCod.Visible = false;
            lblCod.Click += lblCod_Click;
            // 
            // lblcodnumb
            // 
            lblcodnumb.AutoSize = true;
            lblcodnumb.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblcodnumb.ForeColor = SystemColors.ActiveCaption;
            lblcodnumb.Location = new Point(197, 65);
            lblcodnumb.Name = "lblcodnumb";
            lblcodnumb.Size = new Size(0, 28);
            lblcodnumb.TabIndex = 2;
            lblcodnumb.Visible = false;
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLogin.Location = new Point(114, 161);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(61, 28);
            lblLogin.TabIndex = 3;
            lblLogin.Text = "Login";
            lblLogin.Click += label1_Click;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(197, 161);
            btnLogin.MaxLength = 20;
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(189, 27);
            btnLogin.TabIndex = 4;
            // 
            // btnNome
            // 
            btnNome.Location = new Point(197, 121);
            btnNome.MaxLength = 60;
            btnNome.Name = "btnNome";
            btnNome.Size = new Size(460, 27);
            btnNome.TabIndex = 6;
            btnNome.TextChanged += btnNome_TextChanged;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(197, 201);
            txtSenha.MaxLength = 20;
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(189, 27);
            txtSenha.TabIndex = 8;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // dgvFunc
            // 
            dgvFunc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFunc.Location = new Point(197, 363);
            dgvFunc.Name = "dgvFunc";
            dgvFunc.RowHeadersWidth = 51;
            dgvFunc.Size = new Size(460, 120);
            dgvFunc.TabIndex = 9;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtBusca);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(114, 261);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(543, 78);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Pesquisa por funcionário";
            // 
            // txtBusca
            // 
            txtBusca.Location = new Point(83, 29);
            txtBusca.MaxLength = 60;
            txtBusca.Name = "txtBusca";
            txtBusca.Size = new Size(460, 34);
            txtBusca.TabIndex = 11;
            // 
            // btnNovo
            // 
            btnNovo.Location = new Point(727, 121);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(94, 29);
            btnNovo.TabIndex = 11;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = true;
            btnNovo.Click += btnNovo_Click;
            // 
            // btnGravar
            // 
            btnGravar.Location = new Point(727, 161);
            btnGravar.Name = "btnGravar";
            btnGravar.Size = new Size(94, 29);
            btnGravar.TabIndex = 12;
            btnGravar.Text = "Gravar";
            btnGravar.UseVisualStyleBackColor = true;
            // 
            // btnAlterar
            // 
            btnAlterar.Location = new Point(727, 201);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(94, 29);
            btnAlterar.TabIndex = 14;
            btnAlterar.Text = "Alterar";
            btnAlterar.UseVisualStyleBackColor = true;
            // 
            // btnRemover
            // 
            btnRemover.Location = new Point(727, 241);
            btnRemover.Name = "btnRemover";
            btnRemover.Size = new Size(94, 29);
            btnRemover.TabIndex = 13;
            btnRemover.Text = "Remover";
            btnRemover.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(727, 281);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 15;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // txtNome
            // 
            txtNome.AutoSize = true;
            txtNome.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNome.Location = new Point(114, 122);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(66, 28);
            txtNome.TabIndex = 16;
            txtNome.Text = "Nome";
            txtNome.Click += label1_Click_2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(114, 202);
            label1.Name = "label1";
            label1.Size = new Size(65, 28);
            label1.TabIndex = 17;
            label1.Text = "Senha";
            // 
            // frmFuncionario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            Controls.Add(label1);
            Controls.Add(txtNome);
            Controls.Add(btnCancelar);
            Controls.Add(btnAlterar);
            Controls.Add(btnRemover);
            Controls.Add(btnGravar);
            Controls.Add(btnNovo);
            Controls.Add(groupBox1);
            Controls.Add(dgvFunc);
            Controls.Add(txtSenha);
            Controls.Add(btnNome);
            Controls.Add(btnLogin);
            Controls.Add(lblLogin);
            Controls.Add(lblcodnumb);
            Controls.Add(lblCod);
            Controls.Add(lblFunc);
            Name = "frmFuncionario";
            Size = new Size(848, 595);
            Load += frmFuncionario_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFunc).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFunc;
        private Label lblCod;
        private Label lblcodnumb;
        private Label lblLogin;
        private TextBox btnLogin;
        private TextBox btnNome;
        private TextBox txtSenha;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private DataGridView dgvFunc;
        private GroupBox groupBox1;
        private TextBox txtBusca;
        private Button btnNovo;
        private Button btnGravar;
        private Button btnAlterar;
        private Button btnRemover;
        private Button btnCancelar;
        private Label txtNome;
        private Label label1;
    }
}
