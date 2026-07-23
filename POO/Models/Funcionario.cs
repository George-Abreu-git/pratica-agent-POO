using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace POO.Models
{
    public abstract class Funcionario
    {
        public string Nome {get ; private set;}

        public decimal SalarioBase{get; private set;}

        public Funcionario(string nome, decimal salarioBase)
        {
            Nome = nome;
            SalarioBase = salarioBase;
        }

        public virtual decimal CalcularSalario()
        {
            return SalarioBase;
        }
    }
}