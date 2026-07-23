

namespace Heranca.Models
{
    public abstract class Pessoa
    {
        public Pessoa(string nome) 
        {
            Nome = nome;    
        }
        public string Nome{get; set;}
        public int Idade{get; set;}

        public virtual void Apresentar()
        {
            Console.WriteLine($"Olá! Meu nome é {Nome} e tenho {Idade} anos!");
        }
    }
}