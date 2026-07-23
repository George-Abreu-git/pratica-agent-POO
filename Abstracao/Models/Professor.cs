namespace Abstracao.Models
{
    public class Professor : Pessoa
    {
        public Professor(string nome) : base(nome)
        {
        }

        public override void Apresentar()
        {
            Console.WriteLine($"Olá, sou o professor {Nome} e tenho {Idade} anos.");
        }
    }
}
