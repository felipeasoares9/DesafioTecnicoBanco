using ProjetoBanco.Domain.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoBanco.Domain.Clientes
{
    public class PessoaJuridica : Pessoa
    {
        public List<PessoaFisica> Socios { get; private set; }
        public string Cnpj { get; private set; }
        public string RazaoSocial { get; private set; }
        public string NomeFantasia { get; private set; }
        public string InscEstadual { get; private set; }
        public DateTime DataAbertura { get; private set; }

        public double Faturamento { get; private set; }
        public int Idade => Auxiliar.CalcularIdade(DataAbertura);

        public PessoaJuridica(string cnpj, string razaoSocial, string nomeFantasia, string inscEstadual,
                              DateTime dataAbertura, List<PessoaFisica> socios,
                              string endereco, string tel, string email, double faturamentoInicial)
            : base(endereco, tel, email)
        {
            if (string.IsNullOrWhiteSpace(cnpj) || string.IsNullOrWhiteSpace(razaoSocial) ||
                string.IsNullOrWhiteSpace(nomeFantasia) || string.IsNullOrWhiteSpace(inscEstadual))
            {
                throw new ArgumentException("CNPJ, Razão Social, Nome Fantasia e Insc. Estadual são obrigatórios.");
            }

            Socios = socios ?? new List<PessoaFisica>();
            Cnpj = cnpj;
            RazaoSocial = razaoSocial;
            NomeFantasia = nomeFantasia;
            InscEstadual = inscEstadual;
            DataAbertura = dataAbertura;
            Faturamento = faturamentoInicial;
        }

        public void AtualizarFaturamento(double novoFaturamento)
        {
            if (novoFaturamento < 0) throw new ArgumentException("Faturamento não pode ser negativo.");
            Faturamento = novoFaturamento;
        }
    }
}