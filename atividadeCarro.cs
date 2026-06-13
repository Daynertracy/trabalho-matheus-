using System;

// Classe
class Carro
{
    // Atributos
    public string marca;
    public string modelo;
    public int ano;

    // Método
    public void Apresentar()
    {
        Console.WriteLine("Marca: " + marca);
        Console.WriteLine("Modelo: " + modelo);
        Console.WriteLine("Ano: " + ano);
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        // Objeto 1
        Carro carro1 = new Carro();
        carro1.marca = "Volkswagen";
        carro1.modelo = "Gol";
        carro1.ano = 2020;

        // Objeto 2
        Carro carro2 = new Carro();
        carro2.marca = "Chevrolet";
        carro2.modelo = "Onix";
        carro2.ano = 2023;

        Console.WriteLine("=== CARRO 1 ===");
        carro1.Apresentar();

        Console.WriteLine("=== CARRO 2 ===");
        carro2.Apresentar();
    }
}