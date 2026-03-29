using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    class DadosExercicio
    {
        public string GrupoMuscular { get; set; }
        public double Carga { get; set; }
        public int Repeticoes { get; set; }
    }

    static Dictionary<string, DadosExercicio> exercicios = new Dictionary<string, DadosExercicio>(StringComparer.OrdinalIgnoreCase);

    static void Main()
    {
        int opcao;
        do
        {
            ExibirMenu();
            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida. Tente novamente.");
                continue;
            }

            ProcessarOpcao(opcao);

        } while (opcao != 0);
    }

    static void ExibirMenu()
    {
        Console.WriteLine("\n--- SISTEMA DE TREINO ACADEMIA ---");
        Console.WriteLine("1 - Adicionar exercício");
        Console.WriteLine("2 - Listar exercícios");
        Console.WriteLine("3 - Buscar exercício por nome");
        Console.WriteLine("4 - Filtrar por grupo muscular");
        Console.WriteLine("5 - Calcular carga total do treino");
        Console.WriteLine("6 - Exibir exercício mais pesado");
        Console.WriteLine("7 - Remover exercício");
        Console.WriteLine("0 - Sair");
        Console.Write("Escolha uma opção: ");
    }

    static void ProcessarOpcao(int opcao)
    {
        switch (opcao)
        {
            case 1: AdicionarExercicio(); break;
            case 2: ListarExercicios(); break;
            case 3: BuscarPorNome(); break;
            case 4: FiltrarPorGrupo(); break;
            case 5: CalcularCargaTotal(); break;
            case 6: ExibirMaisPesado(); break;
            case 7: RemoverExercicio(); break;
            case 0: Console.WriteLine("Saindo..."); break;
            default: Console.WriteLine("Opção inexistente."); break;
        }
    }

    static void AdicionarExercicio()
    {
        string nome;
        do
        {
            Console.Write("Nome do exercício: ");
            nome = Console.ReadLine();
            
            if (!string.IsNullOrWhiteSpace(nome) && exercicios.ContainsKey(nome))
            {
                Console.WriteLine("Este exercício já está cadastrado. Digite um nome diferente.");
                nome = string.Empty; 
            }
        } while (string.IsNullOrWhiteSpace(nome));

        Console.Write("Grupo muscular (ex: Peito, Perna): ");
        string grupo = Console.ReadLine();

        double carga;
        while (true)
        {
            Console.Write("Carga (kg): ");
            if (double.TryParse(Console.ReadLine(), out carga) && carga >= 0) break;
            Console.WriteLine("Entrada inválida. A carga deve ser >= 0.");
        }

        int reps;
        while (true)
        {
            Console.Write("Repetições: ");
            if (int.TryParse(Console.ReadLine(), out reps) && reps >= 1) break;
            Console.WriteLine("Entrada inválida. Repetições devem ser >= 1.");
        }

        exercicios.Add(nome, new DadosExercicio { GrupoMuscular = grupo, Carga = carga, Repeticoes = reps });

        Console.WriteLine("Exercício cadastrado com sucesso!");
    }

    static void ListarExercicios()
    {
        if (!PossuiDados()) return;

        Console.WriteLine("\n--- LISTA DE EXERCÍCIOS ---");
        foreach (var ex in exercicios)
        {
            Console.WriteLine($"{ex.Key} - {ex.Value.GrupoMuscular} - {ex.Value.Carga}kg - {ex.Value.Repeticoes} reps");
        }
    }

    static void BuscarPorNome()
    {
        if (!PossuiDados()) return;

        Console.Write("Digite o nome para busca: ");
        string busca = Console.ReadLine();

        if (exercicios.TryGetValue(busca, out DadosExercicio dados))
        {
            Console.WriteLine($"Encontrado: {busca} | Grupo: {dados.GrupoMuscular} | Carga: {dados.Carga}kg | Reps: {dados.Repeticoes}");
        }
        else
        {
            Console.WriteLine("Exercício não encontrado.");
        }
    }

    static void FiltrarPorGrupo()
    {
        if (!PossuiDados()) return;

        Console.Write("Digite o grupo muscular: ");
        string grupo = Console.ReadLine();

        var filtrados = exercicios.Where(ex => ex.Value.GrupoMuscular.Equals(grupo, StringComparison.OrdinalIgnoreCase))
                                  .Select(ex => ex.Key)
                                  .ToList();

        if (filtrados.Any())
        {
            Console.WriteLine($"Exercícios de {grupo}: {string.Join(", ", filtrados)}");
        }
        else
        {
            Console.WriteLine("Nenhum exercício encontrado para este grupo.");
        }
    }

    static void CalcularCargaTotal()
    {
        if (!PossuiDados()) return;

        double total = exercicios.Values.Sum(ex => ex.Carga);
        Console.WriteLine($"A carga total do treino é: {total} kg");
    }

    static void ExibirMaisPesado()
    {
        if (!PossuiDados()) return;

        var maisPesado = exercicios.OrderByDescending(ex => ex.Value.Carga).First();

        Console.WriteLine($"Exercício mais pesado: {maisPesado.Key} com {maisPesado.Value.Carga} kg");
    }

    static void RemoverExercicio()
    {
        if (!PossuiDados()) return;

        Console.Write("Nome do exercício a remover: ");
        string busca = Console.ReadLine();

        if (exercicios.Remove(busca))
        {
            Console.WriteLine("Exercício removido com sucesso.");
        }
        else
        {
            Console.WriteLine("Exercício não encontrado.");
        }
    }

    static bool PossuiDados()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Nenhum exercício cadastrado no momento.");
            return false;
        }
        return true;
    }
}