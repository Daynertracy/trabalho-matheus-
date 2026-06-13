using System;

public class Pessoa
{
    // Propriedade automática (auto-implemented)
    public string Nome { get; set; }

    // Propriedade com lógica personalizada
    private int idade;

    public int Idade
    {
        get { return idade; }
        set
        {
            if (value < 0 || value > 150)
                throw new ArgumentException("Idade inválida!");

            idade = value;
        }
    }

    // Propriedade somente leitura (apenas get)
    public bool MaiorDeIdade
    {
        get { return Idade >= 18; }
    }

    // Propriedade com expressão lambda (C# 6+)
    public string Apresentacao => $"Olá, meu nome é {Nome} e tenho {Idade} anos.";
}

// Usando as propriedades
class Program
{
    static void Main()
    {
        Pessoa p = new Pessoa();

        p.Nome = "João";   // Usando set
        p.Idade = 25;      // Usando set com validação

        Console.WriteLine(p.Nome);           // João
        Console.WriteLine(p.MaiorDeIdade);   // True
        Console.WriteLine(p.Apresentacao);   // Olá, meu nome é João e tenho 25 anos
    }
}