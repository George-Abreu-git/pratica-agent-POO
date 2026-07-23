using Encapsulamento.Models;

ContaCorrente c1 = new ContaCorrente(010203, 1000.10M);

if (c1.Sacar(100))
    Console.WriteLine("Saque realizado com sucesso!");
else
    Console.WriteLine("Saldo insuficiente!");

Console.WriteLine($"Seu saldo disponível é: {c1.ObterSaldo():C}");
