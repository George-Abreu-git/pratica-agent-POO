namespace Abstracao.Models
{
    public abstract class Pessoa
    {
        public string Nome { get; set; } = string.Empty;
        public int Idade { get; set; }

        protected Pessoa(string nome)
        {
            Nome = nome;
        }

        public abstract void Apresentar();
    }
}
