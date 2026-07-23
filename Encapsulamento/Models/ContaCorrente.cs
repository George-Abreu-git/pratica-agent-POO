namespace Encapsulamento.Models
{
    public class ContaCorrente
    {
        public ContaCorrente(int numeroConta, decimal saldoInicial)
        {
            if (saldoInicial < 0)
                throw new ArgumentOutOfRangeException(nameof(saldoInicial), "Saldo inicial não pode ser negativo.");

            NumeroConta = numeroConta;
            saldo = saldoInicial;
        }

        public int NumeroConta { get; set; }

        private decimal saldo;

        public bool Sacar(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentOutOfRangeException(nameof(valor), "Valor de saque deve ser positivo.");

            if (saldo < valor)
                return false;

            saldo -= valor;
            return true;
        }

        public decimal ObterSaldo()
        {
            return saldo;
        }
    }
}
