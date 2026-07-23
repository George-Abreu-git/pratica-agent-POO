using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace POO.Models
{
    public class Loja
    {
        private List<Produto> produtosLoja = new List<Produto>();
        private List<Funcionario> funcionarios = new List<Funcionario>();
        
        public void AdicionarFuncionario(Funcionario f)
        {
            funcionarios.Add(f);
        }
        public decimal FolhaPagamento()
        {
            decimal total = 0;

            foreach(Funcionario f in funcionarios)
            {
                total += f.CalcularSalario();
            }

            return total;
        }

        public void AdicionarProdutos(Produto p)
        {
            produtosLoja.Add(p);
        }

         public decimal ValorEstoque()
        {
            decimal totalEstoque = 0;

            foreach(Produto p in produtosLoja)
            {
                totalEstoque += p.Preco * p.Estoque;
            }

            return totalEstoque;
        }

        public void MostrarEstoque()
        {
            foreach (Produto p in produtosLoja)
            {
                Console.WriteLine($"{p.Nome} , {p.Preco:C}, {p.Estoque}");
            }
        }
    }
}