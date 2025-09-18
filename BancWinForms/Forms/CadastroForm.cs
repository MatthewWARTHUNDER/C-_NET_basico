using System;
using System.Windows.Forms;
using BancoWinForms.Models;
using BancoWinForms.Data;
using MySql.Data.MySqlClient;

namespace BancoWinForms.Forms
{
    public class CadastroForm : Form
    {
        private TextBox txtCpf;
        private TextBox txtSenha;
        private Button btnCadastrar;
        private Button btnCancelar;

        private Database database;

        public CadastroForm(Database db)
        {
            database = db;

            this.Text = "Cadastro de Usuário";
            this.Width = 350;
            this.Height = 220;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

 
            Label lblCpf = new Label { Text = "CPF:", Top = 20, Left = 10, Width = 70 };
            txtCpf = new TextBox { Top = 20, Left = 90, Width = 200 };


            Label lblSenha = new Label { Text = "Senha:", Top = 60, Left = 10, Width = 70 };
            txtSenha = new TextBox { Top = 60, Left = 90, Width = 200, PasswordChar = '*' };


            btnCadastrar = new Button { Text = "Cadastrar", Top = 100, Left = 90, Width = 100 };
            btnCadastrar.Click += BtnCadastrar_Click;


            btnCancelar = new Button { Text = "Cancelar", Top = 100, Left = 200, Width = 100 };
            btnCancelar.Click += (s, e) => this.Close();

            this.Controls.Add(lblCpf);
            this.Controls.Add(txtCpf);
            this.Controls.Add(lblSenha);
            this.Controls.Add(txtSenha);
            this.Controls.Add(btnCadastrar);
            this.Controls.Add(btnCancelar);
        }

        private void BtnCadastrar_Click(object sender, EventArgs e)
        {
            string cpf = txtCpf.Text.Trim();
            string senha = txtSenha.Text.Trim();

            if (string.IsNullOrEmpty(cpf) || string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Por favor, preencha todos os campos!");
                return;
            }

            Usuario novoUsuario = new Usuario
            {
                Cpf = cpf,
                Senha = senha,
                Saldo = 0,
                Ativo = true
            };

            try
            {
                using MySqlConnection conn = database.GetConnection();
                conn.Open();

                string sql = "INSERT INTO USUARIOS (cpf, senha, saldo, ativo) VALUES (@cpf, @senha, @saldo, @ativo)";
                using MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@cpf", novoUsuario.Cpf);
                cmd.Parameters.AddWithValue("@senha", novoUsuario.Senha);
                cmd.Parameters.AddWithValue("@saldo", novoUsuario.Saldo);
                cmd.Parameters.AddWithValue("@ativo", novoUsuario.Ativo);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Usuário cadastrado com sucesso!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar usuário: " + ex.Message);
            }
        }
    }
}
