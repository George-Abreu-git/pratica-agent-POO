using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Encapsulamento.Models
{
    public class ContaCorrente
    {

        //Construtor para atribuir um valor ao saldo, de forma externa 
        public ContaCorrente(int numeroConta, decimal saldoInicial)
        {
            NumeroConta = numeroConta;
            saldo = saldoInicial;
        }
        
        //Propriedade que recebe o número da conta-corrente
        public int NumeroConta{get; set;}

        //Valor encapsulado, somente métodos da classe podem alterar ele.
        private decimal saldo;


        //Método que permite sacar e valida o saldo para não permitir saldo negativo.
        public void Sacar(decimal valor)
        {
            if(saldo >= valor)
            {
                Console.WriteLine("Saque realizado com sucesso!");
                saldo -= valor;    
            }
            else
            {
                Console.WriteLine("Saldo insuficiente!");    
            }
            
        }

        //Exibe saldo encapsulado.
        public void ExibirSaldo()
        {
            Console.WriteLine($"Seu saldo disponível é: {saldo}");
        }
    }
}