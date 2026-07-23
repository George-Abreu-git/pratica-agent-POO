namespace Abstracao.Models
{
    public class Aluno : Pessoa
    {
        public Aluno(string nome) : base(nome)
        {
        }

        public override void Apresentar()
        {
            Console.WriteLine($"Olá, sou o aluno {Nome} e tenho {Idade} anos.");
        }
    }
}
