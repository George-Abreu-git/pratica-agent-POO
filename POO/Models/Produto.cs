using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace POO.Models
{
    public class Produto
    {
        public string Nome { get; private set; }
        public decimal Preco
        {
            get;

            private set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Valor não pode ser negativo.");
                }
                field = value;
            }
        }
        public int Estoque { get; private set; }
        public Produto(string nome, decimal preco, int estoque)
        {
            Nome = nome;
            Preco = preco;
            Estoque = estoque;
        }

        public void VenderUnidade(int quantidade)
        {

            if (quantidade <= 0)
            {
                throw new ArgumentException("Quantidade inválida");
            }

            if (quantidade > Estoque)
            {
                Console.WriteLine("Estoque indisponível.");
            }
            else
            {
                Estoque -= quantidade;
            }

        }

        public void ExibirInfo()
        {
            Console.WriteLine($"Produto: {Nome}, Valor: {Preco:C}, Estoque: {Estoque}");
        }
    }

}