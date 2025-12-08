namespace WinFormsApp1
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label5 = new Label();
            panel5 = new Panel();
            panel3 = new Panel();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            btnAcesso = new Label();
            btnEncerrar = new Label();
            pictureBox2 = new PictureBox();
            panel6 = new Panel();
            panel7 = new Panel();
            txtSenha = new TextBox();
            btnSenha = new PictureBox();
            label4 = new Label();
            panel4 = new Panel();
            panel8 = new Panel();
            txtLogin = new TextBox();
            pictureBox3 = new PictureBox();
            btnFechar = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnSenha).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkOrange;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(300, 530);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(40, 232);
            label5.Name = "label5";
            label5.Size = new Size(213, 18);
            label5.TabIndex = 7;
            label5.Text = "biblioteca social digital!";
            // 
            // panel5
            // 
            panel5.BorderStyle = BorderStyle.FixedSingle;
            panel5.Location = new Point(300, 301);
            panel5.Name = "panel5";
            panel5.Size = new Size(447, 39);
            panel5.TabIndex = 6;
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Location = new Point(300, 207);
            panel3.Name = "panel3";
            panel3.Size = new Size(450, 43);
            panel3.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("SimSun", 7.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(0, 493);
            label3.Name = "label3";
            label3.Size = new Size(126, 13);
            label3.TabIndex = 3;
            label3.Text = "Desenvolvido por:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("SimSun", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(0, 506);
            label2.Name = "label2";
            label2.Size = new Size(183, 15);
            label2.TabIndex = 2;
            label2.Text = "Robson Carlos de Faria";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(11, 186);
            label1.Name = "label1";
            label1.Size = new Size(283, 17);
            label1.TabIndex = 1;
            label1.Text = "Bem vindos ao significado moderno de";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.reading_book;
            pictureBox1.Location = new Point(79, 76);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 87);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnAcesso);
            panel2.Controls.Add(btnEncerrar);
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(panel6);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(btnFechar);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(300, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(450, 530);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint_1;
            // 
            // btnAcesso
            // 
            btnAcesso.AutoSize = true;
            btnAcesso.BackColor = Color.FromArgb(255, 192, 128);
            btnAcesso.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAcesso.ForeColor = SystemColors.ActiveCaptionText;
            btnAcesso.Location = new Point(200, 433);
            btnAcesso.Name = "btnAcesso";
            btnAcesso.Size = new Size(70, 18);
            btnAcesso.TabIndex = 10;
            btnAcesso.Text = "Acessar";
            btnAcesso.Click += btnAcesso_Click;
            // 
            // btnEncerrar
            // 
            btnEncerrar.AutoSize = true;
            btnEncerrar.BackColor = Color.FromArgb(255, 192, 128);
            btnEncerrar.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEncerrar.ForeColor = SystemColors.ActiveCaptionText;
            btnEncerrar.Location = new Point(324, 433);
            btnEncerrar.Name = "btnEncerrar";
            btnEncerrar.Size = new Size(84, 18);
            btnEncerrar.TabIndex = 9;
            btnEncerrar.Text = "Encerrar";
            btnEncerrar.Click += btnEncerrar_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.communication;
            pictureBox2.Location = new Point(15, 132);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(44, 38);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // panel6
            // 
            panel6.BackColor = SystemColors.ControlLight;
            panel6.BorderStyle = BorderStyle.FixedSingle;
            panel6.Controls.Add(panel7);
            panel6.Controls.Add(txtSenha);
            panel6.Controls.Add(btnSenha);
            panel6.Location = new Point(3, 297);
            panel6.Name = "panel6";
            panel6.Size = new Size(444, 39);
            panel6.TabIndex = 6;
            panel6.Paint += panel6_Paint;
            // 
            // panel7
            // 
            panel7.BackColor = SystemColors.ControlText;
            panel7.Location = new Point(61, 33);
            panel7.Name = "panel7";
            panel7.Size = new Size(361, 1);
            panel7.TabIndex = 9;
            // 
            // txtSenha
            // 
            txtSenha.BorderStyle = BorderStyle.None;
            txtSenha.Font = new Font("Sylfaen", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSenha.Location = new Point(61, 3);
            txtSenha.MaxLength = 8;
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(361, 27);
            txtSenha.TabIndex = 10;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // btnSenha
            // 
            btnSenha.Image = Properties.Resources._3643767_key_keys_main_password_privilege_icon;
            btnSenha.Location = new Point(-1, 0);
            btnSenha.Name = "btnSenha";
            btnSenha.Size = new Size(44, 38);
            btnSenha.SizeMode = PictureBoxSizeMode.StretchImage;
            btnSenha.TabIndex = 9;
            btnSenha.TabStop = false;
            btnSenha.Click += btnSenha_Click;
            btnSenha.MouseDown += btnSenha_MouseDown;
            btnSenha.MouseUp += btnSenha_MouseUp;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(65, 152);
            label4.Name = "label4";
            label4.Size = new Size(126, 18);
            label4.TabIndex = 4;
            label4.Text = "Faça seu login:";
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ControlLight;
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(panel8);
            panel4.Controls.Add(txtLogin);
            panel4.Controls.Add(pictureBox3);
            panel4.Location = new Point(3, 252);
            panel4.Name = "panel4";
            panel4.Size = new Size(444, 39);
            panel4.TabIndex = 5;
            // 
            // panel8
            // 
            panel8.BackColor = SystemColors.ControlText;
            panel8.Location = new Point(61, 30);
            panel8.Name = "panel8";
            panel8.Size = new Size(361, 1);
            panel8.TabIndex = 10;
            // 
            // txtLogin
            // 
            txtLogin.BorderStyle = BorderStyle.None;
            txtLogin.Font = new Font("Sylfaen", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLogin.Location = new Point(61, 4);
            txtLogin.MaxLength = 20;
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(361, 27);
            txtLogin.TabIndex = 8;
            txtLogin.TextChanged += txtLogin_TextChanged;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.reading_book;
            pictureBox3.Location = new Point(-1, 0);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(44, 38);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 8;
            pictureBox3.TabStop = false;
            // 
            // btnFechar
            // 
            btnFechar.FlatAppearance.BorderSize = 0;
            btnFechar.FlatStyle = FlatStyle.Flat;
            btnFechar.Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFechar.ForeColor = Color.Red;
            btnFechar.Location = new Point(410, 0);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(40, 40);
            btnFechar.TabIndex = 0;
            btnFechar.Text = "X";
            btnFechar.UseVisualStyleBackColor = true;
            btnFechar.Click += btnFechar_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(750, 530);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnSenha).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private PictureBox pictureBox1;
        private Label label3;
        private Label label2;
        private Button btnFechar;
        private Label label4;
        private Panel panel3;
        private Panel panel5;
        private Panel panel4;
        private PictureBox pictureBox2;
        private Panel panel6;
        private PictureBox btnSenha;
        private PictureBox pictureBox3;
        private Label label5;
        private TextBox txtLogin;
        private TextBox txtSenha;
        private Panel panel7;
        private Panel panel8;
        private Label btnEncerrar;
        private Label btnAcesso;
    }
}
