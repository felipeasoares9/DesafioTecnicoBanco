using ProjetoBanco.Domain.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoBanco.Domain.Contas
{
    public class ContaSalario : Conta
    {
        private const double TAXA_SAQUE_SALARIO = 0.0;

        public ContaSalario(Pessoa titular, long numero, int agencia)
            : base(titular, numero, agencia, TAXA_SAQUE_SALARIO)
        {
        }

        public override void Sacar(double valor)
        {
            if (valor <= 0)
                throw new ArgumentException("O valor do saque deve ser positivo.");

            if (Saldo < valor)
            {
                throw new InvalidOperationException("Saldo insuficiente. Conta Salário não permite saldo negativo.");
            }

            Saldo -= valor;
        }

        // Regra de Transferência: Apenas para contas com o mesmo titular.
        public override void Transferir(Conta contaDestino, double valor)
        {
            if (contaDestino.Titular.Id != this.Titular.Id)
            {
                throw new InvalidOperationException("Transferência de Conta Salário permitida apenas para contas com o mesmo titular.");
            }
            base.Transferir(contaDestino, valor);
        }
    }
}