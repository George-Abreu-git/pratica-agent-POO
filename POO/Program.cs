using System;
using System.Collections.Generic;
using System.Linq;
using POO.Models;
using POO.Interface;

namespace POO
{
    class Program
    {
        public static void Main()
        {
            Vendedor v1 = new Vendedor("George", 1500.00M);
            Gerente g1 = new Gerente ("Luiz", 8900.00M);

            List<IPagavel> recibos = new List<IPagavel>();

            recibos.Add(v1);
            recibos.Add(g1);

            foreach(IPagavel p in recibos)
            {
                Console.WriteLine(p.GerarRecibo());
            }

            Produto rafaelo = new Produto("Rafaelo", 49.99M, 5);
            Produto headset = new Produto("Headset Gamer", 229.99M, 10);
            Carrinho c1 = new  Carrinho();
            c1.AdicionarProduto(rafaelo);

            Console.WriteLine($"Produto: {rafaelo.Nome} - Valor {rafaelo.Preco:C} - Total {c1.CalcularTotal():C}");

            Loja NewBalance = new Loja();

            NewBalance.AdicionarFuncionario(v1);
            NewBalance.AdicionarFuncionario(g1);
            NewBalance.AdicionarProdutos(rafaelo);
            NewBalance.AdicionarProdutos(headset);

            NewBalance.MostrarEstoque();

            Console.WriteLine($"NewBalance: Folha Total: {NewBalance.FolhaPagamento():C} - Balanco do Estoque: {NewBalance.ValorEstoque():C}");
            
            

        }
    }
}