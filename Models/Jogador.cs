using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using CopaApi.Models;
using CopaHAS.Models.Enuns;



namespace CopaHAS.Models
{
    public class Jogador
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public int NumeroCamisa { get; set; }
        public string Posicao { get; set; } = string.Empty;
        public int SelecaoId { get; set; } //FK
        public StatusJogador Status { get; set; }
        public Selecao SelecaoIdNavegacao{get;set;} //Nvegacao (N:1)
        
    }
}