namespace Heranca.Models
{
    public class Aluno : Pessoa
    {
        public Aluno(string nome) : base(nome)
        {
        }

        public int Nota { get; set; }

        public override void Apresentar()
        {
            Console.WriteLine($"Olá! Meu nome é {Nome}, tenho {Idade} anos e minha nota é {Nota}!");
        }
    }
}
