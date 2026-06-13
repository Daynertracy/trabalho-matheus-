using System;

// Classe base (superclasse)
public class Animal
{
    public string Nome { get; set; }
    public int Idade { get; set; }

    // Construtor
    public Animal(string nome, int idade)
    {
        Nome = nome;
        Idade = idade;
    }

    // Método virtual - pode ser sobrescrito
    public virtual string EmitirSom()
    {
        return "O animal faz um som";
    }

    public void Dormir()
    {
        Console.WriteLine($"{Nome} está dormindo...");
    }
}

// Classe derivada (subclasse)
public class Cachorro : Animal
{
    public string Raca { get; set; }

    // Construtor chamando o construtor da base
    public Cachorro(string nome, int idade, string raca) : base(nome, idade)
    {
        Raca = raca;
    }

    // Sobrescrevendo o método virtual
    public override string EmitirSom()
    {
        return "Au Au!";
    }

    // Método específico da classe Cachorro
    public void Brincar()
    {
        Console.WriteLine($"{Nome} está brincando de buscar a bolinha!");
    }
}

// Outra classe derivada
public class Gato : Animal
{
    public Gato(string nome, int idade) : base(nome, idade)
    {
    }

    public override string EmitirSom()
    {
        return "Miau!";
    }

    public void Ronronar()
    {
        Console.WriteLine($"{Nome} está ronronando...");
    }
}

// Usando herança
class Program
{
    static void Main()
    {
        Cachorro cachorro = new Cachorro("Rex", 3, "Labrador");
        Gato gato = new Gato("Mimi", 2);

        Console.WriteLine(cachorro.EmitirSom()); // Au Au!
        Console.WriteLine(gato.EmitirSom());     // Miau!

        cachorro.Brincar(); // Método específico
        gato.Ronronar();    // Método específico

        // Polimorfismo
        Animal animal = new Cachorro("Totó", 1, "Vira-lata");
        Console.WriteLine(animal.EmitirSom()); // Au Au! (chama o método sobrescrito)
    }
}