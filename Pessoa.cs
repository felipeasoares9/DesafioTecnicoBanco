using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoBanco.Domain.Clientes
{
    public abstract class Pessoa
    {
        private static int _contadorPessoas = 0;
        public static int NumeroDePessoas => _contadorPessoas;

        public int Id { get; private set; }
        public string Endereco { get; set; }
        public string Tel { get; set; }
        public string Email { get; set; }

        public Pessoa(string endereco, string tel, string email)
        {
            if (string.IsNullOrWhiteSpace(endereco) || string.IsNullOrWhiteSpace(tel) || string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Endereço, Telefone e E-mail são obrigatórios para o cadastro.");
            }

            _contadorPessoas++;
            Id = _contadorPessoas;

            Endereco = endereco;
            Tel = tel;
            Email = email;
        }
    }
}