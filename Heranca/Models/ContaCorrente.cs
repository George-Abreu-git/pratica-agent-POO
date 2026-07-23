namespace Heranca.Models
{
    public class ContaCorrente : Conta
    {
        public override void Creditar(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentOutOfRangeException(nameof(valor), "Valor de crédito deve ser positivo.");

            saldo += valor;
        }

        public void Debitar(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentOutOfRangeException(nameof(valor), "Valor de débito deve ser positivo.");

            if (saldo < valor)
                throw new InvalidOperationException("Saldo insuficiente.");

            saldo -= valor;
        }
    }
}
