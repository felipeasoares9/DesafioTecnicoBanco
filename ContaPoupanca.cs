using ProjetoBanco.Domain.Clientes;
using ProjetoBanco.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoBanco.Domain.Contas
{
	public class ContaPoupanca : Conta, IDepositavel
	{
		private const double TAXA_SAQUE_POUPANCA = 1.50;

		public ContaPoupanca(Pessoa titular, long numero, int agencia)
			: base(titular, numero, agencia, TAXA_SAQUE_POUPANCA)
		{
		}
		public void Depositar(double valor)
		{
			if (valor <= 0)
				throw new ArgumentException("O valor do depósito deve ser positivo.");
			Creditar(valor);
		}

		public override void Sacar(double valor)
		{
			if (valor <= 0)
				throw new ArgumentException("O valor do saque deve ser positivo.");

			double valorTotal = valor + TaxaSaque;

			if (Saldo < valorTotal)
			{
				throw new InvalidOperationException("Saldo insuficiente. Conta Poupança não permite saldo negativo.");
			}

			Saldo -= valorTotal;
		}
	}
}