using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using POO.Interface;

namespace POO.Models
{
    public class Vendedor : Funcionario, IPagavel
    {
        public int Vendas { get; set; }
        public Vendedor(string nome, decimal salarioBase) : base(nome, salarioBase)
        {

        }

        public override decimal CalcularSalario()
        {
            return SalarioBase + (Vendas * 0.05m);
        }

        public string GerarRecibo()
        {
            decimal salario =  CalcularSalario();
            return $"Recibo: {Nome} - {salario:C}";
        }
    }
}