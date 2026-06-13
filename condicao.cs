using System;

namespace ExemploCondicao
{
    class Program
    {
        static void Main()
        {
           Console.WriteLine("Digite sua idade:");
            int idade = Convert.ToInt32(Console.ReadLine());

            if (idade >= 14)
            {
                Console.WriteLine("Você Pode assistir o filme");
            }
            else
            {
                Console.WriteLine("Este Filme não e recomendado para sua idade");
            }
        }
    }
}




