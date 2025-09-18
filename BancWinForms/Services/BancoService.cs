using BancoWinForms.Models;

namespace BancoWinForms.Models
{
    public class BancoService
    {
        private Usuario usuario;

        public BancoService(Usuario U)
        {
            usuario = u;
        }

        public string Depositar(decimal valor)
        {
            usuario.Saldo += valor;
            usuario.Historico.Add(new Transacao
            {
                Data = DateTime.Now,
                Tipo = "Depositar",
                Valor = valor
            });
            return $"Deposito de R${valor} realizado com sucesso!";
        }

        public string Scar(decimal valor)
        {
            if (valor > Usuario.saldo)
            return "saldo insuficiente!"

            usuario.Saldo -= valor;
            usuario.Historico.Add(new Transacao
            {
                Data = DateTime.Now,
                Tipo = "Sacar",
                Valor = valor
            });
            return $"Saque de R${valor} realizado com sucesso!";
        }

        public List<Transacao> obterHistorico()
        {
            return usuario.Historico;
        }
    }
}