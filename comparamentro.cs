using System;

namespace ExemploMetodo
{
    class Program
    {
        static void Main(string[] args)
        {
            // Chamando o método e passando um parâmetro (10)
            int resultado = CalcularDobro(10);

            // Exibindo o resultado
            Console.WriteLine("O dobro é: " + resultado);

            // Outro exemplo com um número diferente
            Console.WriteLine("O dobro de 7 é: " + CalcularDobro(7));
        }

        // Método com parâmetro (int numero) e com retorno (int)
        static int CalcularDobro(int numero)
        {
            int dobro = numero * 2;   // Calcula o dobro
            return dobro;            // Retorna o resultado
        }
    }
}