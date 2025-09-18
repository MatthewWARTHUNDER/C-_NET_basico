using System;
using System.Windows.Forms;
using BancoWinForms.Models;
using BancoWinForms.Services;
using BancoWinForms.Data; 

namespace BancoWinForms.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtCpf;
        private TextBox txtSenha;
        private Button btnLogin;
        private Button btnCadastro;
        private Database database;

        public LoginForm()
        {
            database = new Database(); 

            this.Text = "Login - Banco Central";
            this.Width = 300;
            this.Height = 250;

            Label lblCpf = new Label
            {
                Text = "CPF:",
                Top = 20,
                Left = 10,
                Width = 70
            };
            txtCpf = new TextBox
            {
                Top = 20,
                Left = 90,
                Width = 150
            };

            Label lblSenha = new Label
            {
                Text = "Senha:",
                Top = 60,
                Left = 10,
                Width = 70
            };
            txtSenha = new TextBox
            {
                Top = 60,
                Left = 90,
                Width = 150,
                PasswordChar = '*'
            };

            btnLogin = new Button
            {
                Text = "Entrar",
                Top = 100,
                Left = 90,
                Width = 80
            };
            btnLogin.Click += BtnLogin_Click;

            // Botão de cadastro
            btnCadastro = new Button
            {
                Text = "Cadastrar",
                Top = 100,
                Left = 180,
                Width = 80
            };
            btnCadastro.Click += BtnCadastro_Click;

            this.Controls.Add(lblCpf);
            this.Controls.Add(txtCpf);
            this.Controls.Add(lblSenha);
            this.Controls.Add(txtSenha);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnCadastro);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string cpf = txtCpf.Text;
            string senha = txtSenha.Text;

            Usuario usuario = new Usuario
            {
                Cpf = "012.092.919-83",
                Senha = "Banco123",
                Saldo = 1000,
                Ativo = true
            };

            if (!usuario.Ativo)
            {
                MessageBox.Show("Usuário bloqueado, contate o banco: BancoPUCPR@gmail.com");
                return;
            }

            if (cpf == usuario.Cpf && senha == usuario.Senha)
            {
                BancoService bancoService = new BancoService(usuario);
                MenuForm menu = new MenuForm(bancoService);
                menu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("CPF ou Senha inválidos!");
            }
        }

        private void BtnCadastro_Click(object sender, EventArgs e)
        {
            CadastroForm cadastro = new CadastroForm(database);
            cadastro.ShowDialog(); 
        }
    }
}
