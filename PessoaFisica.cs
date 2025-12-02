using ProjetoBanco.Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoBanco.Domain.Clientes
{
    public class PessoaFisica : Pessoa
    {
        public string Nome { get; private set; }
        public string Sobrenome { get; private set; }
        public string Rg { get; private set; }
        public string Cpf { get; private set; }
        public DateTime DataNasc { get; private set; }

        public int Idade => Auxiliar.CalcularIdade(DataNasc);
        public string FaixaEtaria => Auxiliar.FaixaEtaria(Idade);

        public double Renda { get; set; }

        public PessoaFisica(string nome, string sobrenome, string rg, string cpf, DateTime dataNasc,
                            string endereco, string tel, string email, double renda)
            : base(endereco, tel, email)
        {
            if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(sobrenome) ||
                string.IsNullOrWhiteSpace(rg) || string.IsNullOrWhiteSpace(cpf))
            {
                throw new ArgumentException("Nome, Sobrenome, RG e CPF são obrigatórios.");
            }

            Nome = nome;
            Sobrenome = sobrenome;
            Rg = rg;
            Cpf = cpf;
            DataNasc = dataNasc;
            Renda = renda;
        }
    }
}