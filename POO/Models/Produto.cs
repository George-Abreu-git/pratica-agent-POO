namespace POO.Models
{
    public class Produto
    {
        public string Nome { get; private set; } = string.Empty;

        private decimal preco;
        public decimal Preco
        {
            get => preco;
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Valor não pode ser negativo.", nameof(Preco));
                preco = value;
            }
        }

        public int Estoque { get; private set; }

        public Produto(string nome, decimal preco, int estoque)
        {
            Nome = nome;
            Preco = preco;
            Estoque = estoque;
        }

        public bool VenderUnidade(int quantidade = 1)
        {
            if (quantidade <= 0)
                throw new ArgumentException("Quantidade inválida.", nameof(quantidade));

            if (quantidade > Estoque)
                return false;

            Estoque -= quantidade;
            return true;
        }

        public void ExibirInfo()
        {
            Console.WriteLine($"Produto: {Nome}, Valor: {Preco:C}, Estoque: {Estoque}");
        }
    }
}
