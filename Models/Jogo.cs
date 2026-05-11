using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace CopaApi.Models
{
    public class Jogo
    {
        public int Id {get;set;}
        public DateTime DataHora {get;set;}
        public int EstadioId {get;set;}//FK

        public Estadio EstadioIdNagevagacao {get;set;}

        //N:N
        public List<JogoSelecao> JogoSelecoes {get;set;}
        = new List<JogoSelecao> ();
    }
}