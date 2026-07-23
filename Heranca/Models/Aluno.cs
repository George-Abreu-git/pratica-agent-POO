using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Heranca.Models
{
    public class Aluno : Pessoa
    {
        public Aluno (string nome) : base(nome)
        {
            
        }
        public int Nota { get; set; }

        public override void Apresentar()
        {
            base.Apresentar();
        }

    }
}