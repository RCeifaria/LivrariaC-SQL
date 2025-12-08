namespace WinFormsApp1
{
    public partial class Login : Form
    {

        public Login()
        {
            InitializeComponent();
        }

        // Estabelecendo conexão com banco de dados SQL server

        Microsoft.Data.SqlClient.SqlConnection cn = new Microsoft.Data.SqlClient.SqlConnection(@"Data source=SONS\SQLEXPRESS;integrated security=SSPI;initial Catalog=db_livraria; TrustServerCertificate=True");
        Microsoft.Data.SqlClient.SqlCommand cm = new Microsoft.Data.SqlClient.SqlCommand();
        Microsoft.Data.SqlClient.SqlDataReader dt;

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSenha_MouseDown(object sender, MouseEventArgs e)
        {
            txtSenha.UseSystemPasswordChar = false;
        }

        private void btnSenha_MouseUp(object sender, MouseEventArgs e)
        {
            txtSenha.UseSystemPasswordChar = true;
        }

        private void txtLogin_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        

        private void btnSenha_Click(object sender, EventArgs e)
        {

        }

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEncerrar_Click(object sender, EventArgs e)
        {

        }

        private void btnAcesso_Click(object sender, EventArgs e)
        {
            {
                if (txtLogin.Text == "" || txtSenha.Text == "")
                {
                    MessageBox.Show("Por favor, insira o nome de usuário e senha.", "Atenção aos campos obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                }

                else
                {
                    try
                    {
                        cn.Open();
                        cm.CommandText = " SELECT * FROM tbL_atendente where ds_login = ('" + txtLogin.Text + "') and ds_Senha = ('" + txtSenha.Text + "')";
                        cm.Connection = cn;
                        dt = cm.ExecuteReader();


                        if (dt.HasRows)
                        {

                            frmMenu menu = new frmMenu();
                            menu.Show();
                            this.Hide();
                        }

                        else
                        {
                            MessageBox.Show("Usuário ou senha inválidos!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtLogin.Clear();
                            txtSenha.Clear();
                            txtLogin.Focus();

                        }

                    }
                    catch (Exception erro)
                    {
                        MessageBox.Show(erro.Message);
                        cn.Close();
                    }

                    finally
                    {
                        cn.Close();
                    }
                }
            }
        }
    }
}
