namespace POO.Models
{
    public class Carrinho
    {
        private readonly List<(Produto Produto, int Quantidade)> itens = new();

        public void AdicionarProduto(Produto? produto, int quantidade = 1)
        {
            if (produto is null)
                throw new ArgumentNullException(nameof(produto));

            if (quantidade <= 0)
                throw new ArgumentException("Quantidade deve ser maior que zero.", nameof(quantidade));

            var itemExistente = itens.FirstOrDefault(i => i.Produto == produto);
            if (itemExistente != default)
            {
                itens.Remove(itemExistente);
                itens.Add((produto, itemExistente.Quantidade + quantidade));
            }
            else
            {
                itens.Add((produto, quantidade));
            }
        }

        public decimal CalcularTotal()
        {
            return itens.Sum(i => i.Produto.Preco * i.Quantidade);
        }

        public void ListarItens()
        {
            foreach (var (produto, quantidade) in itens)
            {
                Console.WriteLine($"{produto.Nome} - {produto.Preco:C} x {quantidade} = {produto.Preco * quantidade:C}");
            }
        }
    }
}
