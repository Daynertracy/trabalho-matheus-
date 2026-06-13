using System;
using System.IO;

class Program

{
    static void Main()
    {
        string entrada;
        int numero = 0;

        Console.Write("Digite um número: ");
        entrada = Console.ReadLine();

        try
        {
            // Tenta converter texto para número
            numero = int.Parse(entrada);

            Console.WriteLine($"Você digitou o número: {numero}");
            Console.WriteLine($"O dobro é: {numero * 2}");
        }
        catch (FormatException erro)
        {
            // Erro quando o usuário digita letras ao invés de números
            Console.WriteLine("ERRO: Você não digitou um número válido!");
            Console.WriteLine($"Motivo: {erro.Message}");
        }
        catch (OverflowException erro)
        {
            // Erro quando o número é muito grande ou muito pequeno
            Console.WriteLine("ERRO: Número muito grande ou muito pequeno!");
            Console.WriteLine($"Motivo: {erro.Message}");
        }
        finally
        {
            Console.WriteLine($"\n[Finally] Valor final da variável 'numero': {numero}");
            Console.WriteLine("[Finally] Programa encerrado com sucesso!");
        }

        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}
