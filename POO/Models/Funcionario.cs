namespace POO.Models
{
    public abstract class Funcionario
    {
        public string Nome { get; private set; } = string.Empty;
        public decimal SalarioBase { get; private set; }

        protected Funcionario(string nome, decimal salarioBase)
        {
            Nome =nome;
            SalarioBase = salarioBase;
        }

        public abstract decimal CalcularSalario();

        public string GerarRecibo()
        {
            return $"Recibo: {Nome} - {CalcularSalario():C}";
        }
    }
}
