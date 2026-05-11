using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace CopaApi.Models
{
    public class Tecnico
    {
        public int Id {get;set;}
        public string Nome {get;set;} = string.Empty;
        public int SelecaoId {get;set;}//FK
        public Selecao SelecaoIdNavegacao {get;set;}//Navegacao

    }
}