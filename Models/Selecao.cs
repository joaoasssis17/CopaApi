using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Xml;
using CopaHAS.Models;

namespace CopaApi.Models
{
    public class Selecao
    {
       public int Id {get; set;}
       public string Pais {get; set;} = string.Empty;

       //1:N
       public List<Jogador> Jogadores {get;set;} =
        new List <Jogador>();

       //1:1

       public Tecnico Tecnico {get; set;}

       //N:N 
       public List<JogoSelecao> JogoSelecoes {get;set;} =
        new List<JogoSelecao> ();

    }
}