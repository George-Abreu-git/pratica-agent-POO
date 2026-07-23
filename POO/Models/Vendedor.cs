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
    }
}
