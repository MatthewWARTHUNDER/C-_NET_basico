namespace BancoWinForms.Models
{
    public class Transacao
    {
        public DateTime Data {get; set;}
        public string Tipo {get; set;} 
        public decimal Valor {get; set;} = 0; 
    }
}