using System;
using System.Globalization;

namespace HealthConsoleApp
{
    // Classe que representa um registro de saúde
    // Cada registro guarda:
    //  - Tipo da atividade (ex: exercício, água, sono)
    //  - Data (dia em que foi registrado)
    //  - Valor (ex: minutos, litros, horas)
    public class HealthRecord
    {
        public string Tipo;      // Tipo de atividade ("exercicio", "agua", "sono")
        public DateTime Data;    // Data do registro no formato dd/MM/yyyy
        public double Valor;     // Valor numérico associado (ex: 30 minutos, 2 litros, 7 horas)
    }

    class Program
    {
        // ===========================================
        // ARMAZENAMENTO DOS DADOS
        // ===========================================
        static HealthRecord[] registros = new HealthRecord[64];  // Capacidade inicial: 64 registros
        static int qtd = 0; // Quantidade atual de registros armazenados

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Rastreador de Atividades de Saúde (Console) ===");

            while (true)
            {
                MostrarMenu();
                var opc = LerOpcaoMenu();

                switch (opc)
                {
                    case 1: AdicionarRegistro(); break;
                    case 2: ListarRegistros(); break;
                    case 3: ExibirEstatisticas(); break;
                    case 4:
                        Console.WriteLine("Encerrando... até mais!");
                        return;
                }

                Console.WriteLine("\nPressione ENTER para continuar...");
                Console.ReadLine();
            }
        }

        static void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("=== Rastreador de Atividades de Saúde ===");
            Console.WriteLine("1) Adicionar registro");
            Console.WriteLine("2) Listar registros");
            Console.WriteLine("3) Exibir estatísticas");
            Console.WriteLine("4) Sair");
            Console.Write("Escolha uma opção (1-4): ");
        }

        static int LerOpcaoMenu()
        {
            while (true)
            {
                string? s = Console.ReadLine();
                if (int.TryParse(s, out int n) && n >= 1 && n <= 4)
                    return n;
                Console.Write("Opção inválida. Digite 1, 2, 3 ou 4: ");
            }
        }

        static void AdicionarRegistro()
        {
            Console.Clear();
            Console.WriteLine("=== Adicionar Registro ===");

            string tipo = LerTipoAtividade();
            DateTime data = LerData("Informe a data (dd/MM/yyyy): ");
            double valor = LerNumeroNaoNegativo($"Informe o valor ({RotuloValor(tipo)}): ");

            GarantirCapacidade();
            registros[qtd++] = new HealthRecord { Tipo = tipo, Data = data, Valor = valor };

            Console.WriteLine("\n✅ Registro adicionado com sucesso!");
        }

        static void ListarRegistros()
        {
            Console.Clear();
            Console.WriteLine("=== Lista de Registros ===");
            if (qtd == 0)
            {
                Console.WriteLine("Nenhum registro cadastrado ainda.");
                return;
            }

            Console.WriteLine("{0,-12} | {1,-10} | {2,8}", "Tipo", "Data", "Valor");
            Console.WriteLine(new string('-', 36));

            for (int i = 0; i < qtd; i++)
            {
                var r = registros[i];
                Console.WriteLine("{0,-12} | {1,-10} | {2,8}",
                    TituloTipo(r.Tipo),
                    r.Data.ToString("dd/MM/yyyy"),
                    r.Valor.ToString("0.##", CultureInfo.InvariantCulture));
            }
        }

        static void ExibirEstatisticas()
        {
            Console.Clear();
            Console.WriteLine("=== Estatísticas ===");
            if (qtd == 0)
            {
                Console.WriteLine("Nenhum dado para calcular estatísticas.");
                return;
            }

            ExibirStatsPorTipo("exercicio");
            ExibirStatsPorTipo("agua");
            ExibirStatsPorTipo("sono");
        }

        static void ExibirStatsPorTipo(string tipo)
        {
            double soma = 0;
            int cont = 0;
            for (int i = 0; i < qtd; i++)
            {
                if (registros[i].Tipo == tipo)
                {
                    soma += registros[i].Valor;
                    cont++;
                }
            }

            Console.WriteLine($"\n{TituloTipo(tipo)}:");
            if (cont == 0)
            {
                Console.WriteLine("  • Sem registros.");
            }
            else
            {
                double media = soma / cont;
                Console.WriteLine($"  • Total: {soma:0.##} {Unidade(tipo)}");
                Console.WriteLine($"  • Média: {media:0.##} {Unidade(tipo)}");
                Console.WriteLine($"  • Registros: {cont}");
            }
        }

        static string LerTipoAtividade()
        {
            Console.WriteLine("Tipos: 1) Exercício (min)  2) Água (L)  3) Sono (h)");
            Console.Write("Escolha o tipo (1-3): ");
            while (true)
            {
                string? s = Console.ReadLine();
                if (int.TryParse(s, out int n))
                {
                    if (n == 1) return "exercicio";
                    if (n == 2) return "agua";
                    if (n == 3) return "sono";
                }
                Console.Write("Inválido. Digite 1 (Exercício), 2 (Água) ou 3 (Sono): ");
            }
        }

        static DateTime LerData(string mensagem)
        {
            Console.Write(mensagem);
            while (true)
            {
                string? s = Console.ReadLine();
                if (DateTime.TryParseExact(s, "dd/MM/yyyy", CultureInfo.InvariantCulture,
                                           DateTimeStyles.None, out DateTime dt))
                {
                    return dt;
                }
                Console.Write("Data inválida. Use dd/MM/yyyy: ");
            }
        }

        static double LerNumeroNaoNegativo(string mensagem)
        {
            Console.Write(mensagem);
            while (true)
            {
                string? s = Console.ReadLine();
                if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= 0)
                {
                    return v;
                }
                Console.Write("Valor inválido. Use número ≥ 0 (ponto como separador decimal se necessário): ");
            }
        }

        static void GarantirCapacidade()
        {
            if (qtd >= registros.Length)
            {
                Array.Resize(ref registros, registros.Length * 2);
            }
        }

        static string RotuloValor(string tipo) =>
            tipo switch
            {
                "exercicio" => "minutos de exercício",
                "agua" => "litros de água",
                "sono" => "horas de sono",
                _ => "valor"
            };

        static string Unidade(string tipo) =>
            tipo switch
            {
                "exercicio" => "min",
                "agua" => "L",
                "sono" => "h",
                _ => ""
            };

        static string TituloTipo(string tipo) =>
            tipo switch
            {
                "exercicio" => "Exercício",
                "agua" => "Água",
                "sono" => "Sono",
                _ => "Desconhecido"
            };
    }
}
