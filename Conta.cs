using ProjetoBanco.Domain.Clientes;
using ProjetoBanco.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoBanco.Domain.Contas
{
    public abstract class Conta
    {
        public Pessoa Titular { get; private set; }
        public long Numero { get; private set; }
        public int Agencia { get; private set; }
        public double Saldo { get; protected set; } = 0.0;
        public double TaxaSaque { get; protected set; }

        public Conta(Pessoa titular, long numero, int agencia, double taxaSaque)
        {
            Titular = titular ?? throw new ArgumentNullException(nameof(titular), "Toda conta deve ter um titular.");
            Numero = numero;
            Agencia = agencia;
            TaxaSaque = taxaSaque;
        }

        public abstract void Sacar(double valor);

        public double ConsultarSaldo()
        {
            return Saldo;
        }
        protected void Creditar(double valor)
        {
            Saldo += valor;
        }

        public virtual void Transferir(Conta contaDestino, double valor)
        {
            if (contaDestino == null)
                throw new ArgumentNullException(nameof(contaDestino), "Conta de destino não pode ser nula.");

            if (valor <= 0)
                throw new ArgumentException("O valor da transferência deve ser positivo.");
            Sacar(valor + TaxaSaque);
            contaDestino.Creditar(valor);
        }
    }
}