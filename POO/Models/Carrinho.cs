using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace POO.Models
{
    public class Carrinho
    {
        private List<Produto> produtos = new List<Produto>();

        public void AdicionarProduto(Produto p)
        {
            produtos.Add(p);
        }

        public decimal CalcularTotal()
        {
            decimal total =0;

            foreach (Produto p in produtos)
            {
                total += p.Preco;
            }

            return total;
        }

        public void ListarItens()
        {
            foreach (Produto p in produtos)
            {
                p.ExibirInfo();
            }
        } 
    }
}