using POO.Interface;

namespace POO.Models
{
    public class Gerente : Funcionario, IPagavel
    {
        public decimal Bonus { get; set; }

        public Gerente(string nome, decimal salarioBase) : base(nome, salarioBase)
        {
        }

        public override decimal CalcularSalario()
        {
            return SalarioBase + Bonus;
        }
    }
}
