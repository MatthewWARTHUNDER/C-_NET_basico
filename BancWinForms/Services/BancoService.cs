using BancoWinForms.Models;
using System;
using System.Collections.Generic;

namespace BancoWinForms.Services
{
    public class BancoService
    {
        private Usuario usuario;

        public BancoService(Usuario u)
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
            return $"Depósito de R${valor} realizado com sucesso!";
        }

        public string Sacar(decimal valor)
        {
            if (valor > usuario.Saldo)
                return "Saldo insuficiente!";

            usuario.Saldo -= valor;
            usuario.Historico.Add(new Transacao
            {
                Data = DateTime.Now,
                Tipo = "Sacar",
                Valor = valor
            });
            return $"Saque de R${valor} realizado com sucesso!";
        }

        public decimal VerSaldo()
        {
            return usuario.Saldo;
        }

        public List<Transacao> ObterHistorico()
        {
            return usuario.Historico;
        }
    }
}
