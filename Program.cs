using ProjetoBanco.Domain.Clientes;
using ProjetoBanco.Domain.Contas;
using System;
using System.Collections.Generic;

namespace ProjetoBanco.App
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("--- Cadastro de Clientes e Contas ---");

            // 1. Pessoa Física (PF) - Ana: Renda R$ 8000.00 (Qualifica para Especial)
            var pfAna = new PessoaFisica(
                nome: "Ana", sobrenome: "Silva", rg: "1234", cpf: "5678", dataNasc: new DateTime(1985, 1, 15),
                endereco: "Rua A, 100", tel: "9999-0000", email: "ana@email.com", renda: 8000.00
            );

            // 2. Pessoa Física (PF) - Bruno: Renda R$ 3000.00 (Qualifica para Simples)
            var pfBruno = new PessoaFisica(
                nome: "Bruno", sobrenome: "Souza", rg: "4321", cpf: "8765", dataNasc: new DateTime(2000, 5, 20),
                endereco: "Av B, 200", tel: "8888-1111", email: "bruno@email.com", renda: 3000.00
            );

            // 3. Conta Corrente Especial (Titular: Ana)
            // Limite: 250% de 8000 = R$ 20.000,00
            var ccAna = new ContaCorrente(pfAna, 1001, 1, 1.00);
            Console.WriteLine($"CC Especial ({pfAna.Nome}): Tipo={ccAna.Tipo}, Limite={ccAna.Limite:C}");

            // 4. Conta Salário (Titular: Bruno)
            var csBruno = new ContaSalario(pfBruno, 2002, 1);
            // Saldo inicial é 0.00. Não podemos chamar Depositar publicamente.
            Console.WriteLine($"CS ({pfBruno.Nome}): Saldo Inicial={csBruno.ConsultarSaldo():C}");

            // 5. Conta Poupança (Titular: Bruno) - Para receber transferência da Conta Salário.
            var cpBruno = new ContaPoupanca(pfBruno, 3003, 1);
            cpBruno.Depositar(500.00);
            Console.WriteLine($"CP ({pfBruno.Nome}): Saldo Inicial={cpBruno.ConsultarSaldo():C}");

            Console.WriteLine("\n--- Simulação de Operações ---");

            // Simulação 1: Depósito em Conta Corrente (CC Ana)
            ccAna.Depositar(1000.00);
            Console.WriteLine($"Saldo CC Ana após Depósito: {ccAna.ConsultarSaldo():C}");

            // Simulação 2: Crédito de salário na Conta Salário (usando o método Creditar interno)
            // Conta Poupança Bruno transfere para Conta Salário Bruno (mesmo titular)
            cpBruno.Transferir(csBruno, 200.00);
            Console.WriteLine($"Transferência CP -> CS de 200.00 OK (Titulares iguais).");
            Console.WriteLine($"Novo Saldo CS Bruno: {csBruno.ConsultarSaldo():C}");

            // Simulação 3: Saque na Conta Corrente que usa o limite
            Console.WriteLine($"\n--- Simulação 3: Saque com Uso de Limite ---");
            Console.WriteLine($"Saldo CC Ana antes do saque: {ccAna.ConsultarSaldo():C}");
            ccAna.Sacar(5000.00);
            Console.WriteLine($"Saldo CC Ana após saque de 5000: {ccAna.ConsultarSaldo():C}");

            // Simulação 4: Saque que excede o limite da Conta Corrente
            Console.WriteLine($"\n--- Simulação 4: Saque que Excede Limite ---");
            try
            {
                Console.WriteLine($"Tentando sacar 25.000,00 (Excede o limite de {ccAna.Limite:C})...");
                ccAna.Sacar(25000.00); // Isso deve falhar!
                Console.WriteLine("ERRO: O saque deveria ter falhado, mas passou.");
            }
            catch (InvalidOperationException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERRO DE REGRA DE NEGÓCIO]");
                Console.WriteLine($"DETALHE: {ex.Message}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERRO INESPERADO: {ex.Message}");
            }

            Console.WriteLine("\n--- Fim da Execução. Pressione qualquer tecla para sair. ---");
            Console.ReadKey();
        }
    }
}