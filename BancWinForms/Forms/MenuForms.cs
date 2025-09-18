using System;
using System.Windows.Forms;
using BancoWinForms.Services;
using BancoWinForms.Models;

namespace BancoWinForms.Forms
{
    public class MenuForm : Form
    {
        private BancoService bancoService;
        private Label lblSaldo;
        private Button btnDepositar;
        private Button btnSacar;
        private Button btnHistorico;

        public MenuForm(BancoService service)
        {
            bancoService = service;

            this.Text = "Menu do Usuário";
            this.Width = 300;
            this.Height = 250;

            lblSaldo = new Label() { Text = $"Saldo: R${bancoService.VerSaldo()}", Top = 20, Left = 20, Width = 200 };
            this.Controls.Add(lblSaldo);


            btnDepositar = new Button() { Text = "Depositar", Top = 60, Left = 20, Width = 100 };
            btnDepositar.Click += BtnDepositar_Click;
            this.Controls.Add(btnDepositar);


            btnSacar = new Button() { Text = "Sacar", Top = 100, Left = 20, Width = 100 };
            btnSacar.Click += BtnSacar_Click;
            this.Controls.Add(btnSacar);


            btnHistorico = new Button() { Text = "Histórico", Top = 140, Left = 20, Width = 100 };
            btnHistorico.Click += BtnHistorico_Click;
            this.Controls.Add(btnHistorico);
        }

        private void BtnDepositar_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox("Digite o valor para depósito:", "Depósito", "0");
            if (decimal.TryParse(input, out decimal valor))
            {
                string msg = bancoService.Depositar(valor);
                MessageBox.Show(msg);
                AtualizarSaldo();
            }
        }

        private void BtnSacar_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox("Digite o valor para saque:", "Saque", "0");
            if (decimal.TryParse(input, out decimal valor))
            {
                string msg = bancoService.Sacar(valor);
                MessageBox.Show(msg);
                AtualizarSaldo();
            }
        }

        private void BtnHistorico_Click(object sender, EventArgs e)
        {
            var historico = new HistoricoForm(bancoService);
            historico.ShowDialog(); 
        }


        private void AtualizarSaldo()
        {
            lblSaldo.Text = $"Saldo: R${bancoService.VerSaldo()}";
        }
    }
}
