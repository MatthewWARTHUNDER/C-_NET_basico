using System;
using System.Windows.Forms;
using BancoWinForms.Services;

namespace BancoWinForms.Forms
{
    public class HistoricoForm : Form
    {
        private BancoService bancoService;
        private ListBox lstHistorico;

        public HistoricoForm(BancoService service)
        {
            bancoService = service;

            this.Text = "Histórico de Transações";
            this.Width = 400;
            this.Height = 300;

            lstHistorico = new ListBox
            {
                Dock = DockStyle.Fill
            };
            this.Controls.Add(lstHistorico);

            CarregarHistorico();
        }

        private void CarregarHistorico()
        {
            lstHistorico.Items.Clear();
            foreach (var t in bancoService.ObterHistorico())
            {
                lstHistorico.Items.Add($"{t.Data} - {t.Tipo} - R${t.Valor}");
            }
        }
    }
}