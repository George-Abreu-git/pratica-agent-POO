namespace Heranca.Models
{
    public class Professor : Pessoa
    {
        public Professor(string nome) : base(nome)
        {
        }

        public double Salario { get; set; }

        public override void Apresentar()
        {
            Console.WriteLine($"Olá! Meu nome é {Nome}, tenho {Idade} anos e meu salário é R$ {Salario:F2}!");
        }
    }
}
