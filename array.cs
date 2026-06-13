using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ESTUDANDO ARRAYS EM C# ===\n");

        // 1. ARRAY UNIDIMENSIONAL (Vetor)
        Console.WriteLine("1. ARRAY SIMPLES (Vetor):");

        int[] numeros = new int[] { 10, 20, 30, 40, 50 };

        for (int i = 0; i < numeros.Length; i++)
        {
            Console.WriteLine($"Posição {i} - {numeros[i]}");
        }

        Console.WriteLine($"Total de elementos: {numeros.Length}\n");

        // 2. ARRAY MULTIDIMENSIONAL (Matriz)
        Console.WriteLine("2. ARRAY MULTIDIMENSIONAL (Matriz 3x3):");

        int[,] matriz = new int[3, 3]
        {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };

        // Percorrendo a matriz
        for (int linha = 0; linha < 3; linha++)
        {
            for (int coluna = 0; coluna < 3; coluna++)
            {
                Console.Write($"{matriz[linha, coluna]} ");
            }

            Console.WriteLine();
        }

        Console.WriteLine();

        // 3. ARRAY CUSTOMIZADO (Jagged Array)
        Console.WriteLine("3. ARRAY CUSTOMIZADO (Jagged Array - formato irregular):");

        int[][] jagged = new int[3][];

        jagged[0] = new int[] { 1, 2 };
        jagged[1] = new int[] { 3, 4, 5 };
        jagged[2] = new int[] { 6, 7, 8, 9 };

        // Percorrendo o jagged array
        for (int i = 0; i < jagged.Length; i++)
        {
            Console.Write($"Linha {i}: ");

            for (int j = 0; j < jagged[i].Length; j++)
            {
                Console.Write($"{jagged[i][j]} ");
            }

            Console.WriteLine($"(Total: {jagged[i].Length} elementos)");
        }

        Console.WriteLine("\n=== FIM ===");

        Console.ReadLine(); // Pausa para ver o resultado
    }
}