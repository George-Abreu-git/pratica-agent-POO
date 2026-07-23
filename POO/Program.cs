using System;
using POO.Models;
using POO.Interface;

Vendedor v1 = new Vendedor("George", 1500.00M);
Gerente g1 = new Gerente("Luiz", 8900.00M);

List<IPagavel> recibos = new List<IPagavel> { v1, g1 };

foreach (IPagavel p in recibos)
{
    Console.WriteLine(p.GerarRecibo());
}

Produto rafaelo = new Produto("Rafaelo", 49.99M, 5);
Produto headset = new Produto("Headset Gamer", 229.99M, 10);
Carrinho c1 = new Carrinho();
c1.AdicionarProduto(rafaelo, 2);
c1.AdicionarProduto(headset);

Console.WriteLine($"Produto: {rafaelo.Nome} - Valor {rafaelo.Preco:C} - Total {c1.CalcularTotal():C}");

Loja newBalance = new Loja();
newBalance.AdicionarFuncionario(v1);
newBalance.AdicionarFuncionario(g1);
newBalance.AdicionarProdutos(rafaelo);
newBalance.AdicionarProdutos(headset);

newBalance.MostrarEstoque();

Console.WriteLine($"NewBalance: Folha Total: {newBalance.FolhaPagamento():C} - Balanço do Estoque: {newBalance.ValorEstoque():C}");
