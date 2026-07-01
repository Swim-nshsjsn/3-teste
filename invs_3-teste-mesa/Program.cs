using System;
using System.Collections.Generic;

namespace TrabalhoFinanceiroPOO
{
    // =================================================================================
    // POO: Classe que representa a regra de negócio do Investimento e do Resgate
    // =================================================================================
    public class SimuladorResgate
    {
        // Atributos/Propriedades da classe (Encapsulamento)
        public decimal ValorInvestido { get; set; }
        public decimal TaxaJuros { get; set; }
        public int PeriodoMeses { get; set; }

        // Construtor: Inicializa os dados do investimento
        public SimuladorResgate(decimal valorInvestido, decimal taxaJuros, int periodoMeses)
        {
            ValorInvestido = valorInvestido;
            TaxaJuros = taxaJuros;
            PeriodoMeses = periodoMeses; // No Problema 7, fixado em 5 meses
        }

        // Método que calcula o Resgate e retorna os dados formatados para a tabela
        public void ExibirLinhaTabela()
        {
            // Fórmula dos Juros Simples: Juros = Capital * Taxa * Tempo
            decimal resgateRendimento = ValorInvestido * TaxaJuros * PeriodoMeses;

            // Como todo o rendimento foi sacado, o Saldo Líquido que sobra é o capital inicial
            decimal saldoLiquidoRestante = ValorInvestido;

            // Imprime os dados alinhados perfeitamente nas colunas da tabela
            Console.WriteLine("{0,-16:C2} | {1,-14:P2} | {2,-13} | {3,-15:C2} | {4,-15:C2}",
                ValorInvestido,
                TaxaJuros,
                PeriodoMeses + " meses",
                resgateRendimento,
                saldoLiquidoRestante);
        }
    }

    // =================================================================================
    // CLASSE PRINCIPAL: Execução do programa
    // =================================================================================
    class Program
    {
        static void Main(string[] args)
        {
            // Garante que o console vai mostrar o símbolo do Real (R$) corretamente
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Criando a lista de objetos (POO) com os 3 cenários do enunciado
            // Passamos o Valor Inicial, a Taxa convertida para decimal e o período de 5 meses
            List<SimuladorResgate> listaCenarios = new List<SimuladorResgate>()
            {
                new SimuladorResgate(1000.00m, 0.0300m, 5),   // Cenário 1: 1.000 a 3%
                new SimuladorResgate(5500.00m, 0.0248m, 5),   // Cenário 2: 5.500 a 2,48%
                new SimuladorResgate(12000.00m, 0.0200m, 5)   // Cenário 3: 12.000 a 2%
            };

            // MONTANDO A TABELA SOLICITADA NO PROBLEMA 8
            Console.WriteLine("=========================================================================================");
            Console.WriteLine("                TABELA DE RESGATES NO 5º MÊS (PROBLEMA 7 E 8) - JUROS SIMPLES            ");
            Console.WriteLine("=========================================================================================");

            // Cabeçalho estruturado da tabela
            Console.WriteLine("{0,-16} | {1,-14} | {2,-13} | {3,-15} | {4,-15}",
                "Valor Investido", "Taxa de Juros", "Período", "Resgate", "Saldo Líquido");
            Console.WriteLine("-----------------------------------------------------------------------------------------");

            // O laço foreach percorre cada objeto cadastrado e manda ele calcular e mostrar sua linha
            foreach (var cenario in listaCenarios)
            {
                cenario.ExibirLinhaTabela();
            }

            Console.WriteLine("=========================================================================================");
            Console.WriteLine("\nPrograma executado com sucesso. Pressione qualquer tecla para fechar...");
            Console.ReadKey();
        }
    }
}