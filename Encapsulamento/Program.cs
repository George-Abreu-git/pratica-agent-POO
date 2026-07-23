using Encapsulamento.Models;

ContaCorrente c1 = new ContaCorrente(010203, 1000.10M);

c1.Sacar(100);

c1.ExibirSaldo();