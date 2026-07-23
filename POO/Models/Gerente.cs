using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using POO.Interface;

namespace POO.Models
{
    public class Gerente : Funcionario , IPagavel
    {
        public decimal Bonus{get; set;}
        public Gerente(string nome, decimal salarioBase) : base (nome, salarioBase)
        {
            
        }

        public override decimal CalcularSalario()
        {
            return SalarioBase + Bonus;
        }

        public string GerarRecibo()
        {
            decimal salario =  CalcularSalario();

            return $"Recibo: {Nome} - {salario:C}";
        }

    }
}