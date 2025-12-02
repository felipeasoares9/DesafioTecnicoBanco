using ProjetoBanco.Domain.Clientes;
using ProjetoBanco.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoBanco.Domain.Contas
{
    public class ContaCorrente : Conta, IDepositavel
    {
        public string Tipo { get; private set; }
        public double Limite { get; private set; }
        public double TaxaDoLimite { get; private set; }

        private const double PERCENTUAL_LIMITE_SIMPLES = 1.50;
        private const double PERCENTUAL_LIMITE_ESPECIAL = 2.50;
        private const double TAXA_JUROS_SIMPLES = 0.05;
        private const double TAXA_JUROS_ESPECIAL = 0.02;
        private const double RENDA_MINIMA_ESPECIAL = 5000.00;

        public ContaCorrente(Pessoa titular, long numero, int agencia, double taxaSaque)
            : base(titular, numero, agencia, taxaSaque)
        {
            double rendaOuFaturamento = 0.0;
            if (titular is PessoaFisica pf)
            {
                rendaOuFaturamento = pf.Renda;
            }
            else if (titular is PessoaJuridica pj)
            {
                rendaOuFaturamento = pj.Faturamento;
            }

            // Definição do Tipo e Limite
            if (rendaOuFaturamento > RENDA_MINIMA_ESPECIAL)
            {
                Tipo = "ESPECIAL";
                TaxaDoLimite = TAXA_JUROS_ESPECIAL;
                Limite = rendaOuFaturamento * PERCENTUAL_LIMITE_ESPECIAL;
            }
            else
            {
                Tipo = "SIMPLES";
                TaxaDoLimite = TAXA_JUROS_SIMPLES;
                Limite = rendaOuFaturamento * PERCENTUAL_LIMITE_SIMPLES;
            }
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

            if (Saldo - valorTotal < -Limite)
            {
                throw new InvalidOperationException($"Saque excede o limite de crédito. Saldo permitido: {-Limite:C}.");
            }

            Saldo -= valorTotal;
        }

        public void Pagar(string codigoBarras, double valor)
        {
            if (valor <= 0)
                throw new ArgumentException("O valor do pagamento deve ser positivo.");

            if (Saldo - valor < -Limite)
            {
                throw new InvalidOperationException("Pagamento excede o limite de crédito.");
            }

            Saldo -= valor;
            Console.WriteLine($"Pagamento de {valor:C} processado com sucesso para o código {codigoBarras}.");
        }

        public void Emprestimo(double valor)
        {
            if (valor <= 0)
                throw new ArgumentException("O valor do empréstimo deve ser positivo.");

            Creditar(valor);
            Console.WriteLine($"Empréstimo de {valor:C} creditado na conta.");
        }
    }
}