namespace BancoWinForms.Models
{
    public class Usuario
    {
        public string Cpf {get; set;}
        public string Senha {get; set;}
        public decimal Saldo {get; set;} = 0;
        public bool Ativo {get; set;} = true;

        public List<Transacao> Historico {get; set;} = new List<Transacao>();
    }
}