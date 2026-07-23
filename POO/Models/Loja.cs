using System;
using System.Collections.Generic;
using System.Linq;

namespace POO.Models
{
    public class Loja
    {
        private readonly List<Produto> produtosLoja = new();
        private readonly List<Funcionario> funcionarios = new();

        public void AdicionarFuncionario(Funcionario f)
        {
            funcionarios.Add(f);
        }

        public decimal FolhaPagamento()
        {
            return funcionarios.Sum(f => f.CalcularSalario());
        }

        public void AdicionarProdutos(Produto p)
        {
            produtosLoja.Add(p);
        }

        public decimal ValorEstoque()
        {
            return produtosLoja.Sum(p => p.Preco * p.Estoque);
        }

        public void MostrarEstoque()
        {
            foreach (Produto p in produtosLoja)
            {
                Console.WriteLine($"{p.Nome}, {p.Preco:C}, {p.Estoque}");
            }
        }
    }
}
