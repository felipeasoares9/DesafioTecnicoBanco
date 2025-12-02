using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoBanco.Domain.Utils
{
    public static class Auxiliar
    {
        public static int CalcularIdade(DateTime dataNascimentoOuAbertura)
        {
            var hoje = DateTime.Today;
            var idade = hoje.Year - dataNascimentoOuAbertura.Year;

            if (dataNascimentoOuAbertura.Date > hoje.AddYears(-idade))
            {
                idade--;
            }
            return idade;
        }

        public static string FaixaEtaria(int idade)
        {
            if (idade <= 11)
                return "criança";
            if (idade >= 12 && idade <= 21)
                return "jovem";
            if (idade >= 22 && idade <= 59)
                return "adulto";
            return "idoso"; // >= 60
        }
    }
}