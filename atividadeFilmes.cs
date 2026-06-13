using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ESTUDANDO ARRAYS EM C# ===\n");

        // 1. ARRAY SIMPLES
        Console.WriteLine("1. LISTA DE FILMES:");

        string[] filmes =
        {
            "Your Name",
            "Interestelar",
            "Vingadores: Ultimato",
            "A Viagem de Chihiro",
            "Hotel Transilvânia"
        };

        for (int i = 0; i < filmes.Length; i++)
        {
            Console.WriteLine($"Filme {i + 1}: {filmes[i]}");
        }

        Console.WriteLine($"\nTotal de filmes: {filmes.Length}\n");

        // 2. MATRIZ COM INFORMAÇÕES DOS FILMES
        Console.WriteLine("2. INFORMAÇÕES DOS FILMES:");

        string[,] matriz =
        {
            { "Your Name", "2016", "Romance/Fantasia" },
            { "Interestelar", "2014", "Ficção Científica" },
            { "Vingadores: Ultimato", "2019", "Ação" },
            { "A Viagem de Chihiro", "2001", "Animação/Fantasia" },
            { "Hotel Transilvânia", "2012", "Comédia/Animação" }
        };

        for (int linha = 0; linha < 5; linha++)
        {
            Console.WriteLine(
                $"Filme: {matriz[linha, 0]} | " +
                $"Ano: {matriz[linha, 1]} | " +
                $"Gênero: {matriz[linha, 2]}"
            );
        }

        Console.WriteLine("\n=== FIM ===");

        Console.ReadLine();
    }
}