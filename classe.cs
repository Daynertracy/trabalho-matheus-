using System;

// Classe definida FORA do método Main
class Pessoa
{
    // Atributos (características)
    public string nome = "Matheus";
    public int idade = 26;
    public string cidade = "Ribeirão das Neves";

    // Método (comportamento)
    public void apresentar()
    {
        Console.WriteLine("Olá! Eu sou " + nome);
        Console.WriteLine("Tenho " + idade + " anos");
        Console.WriteLine("Moro em " + cidade);
    }
}

class Program
{
    static void Main()
    {
        // Criando um objeto a partir da classe
        Pessoa pessoa1 = new Pessoa();

        // Chamando o método
        pessoa1.apresentar();
    }
}