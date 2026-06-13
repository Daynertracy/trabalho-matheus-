using System; // Importa recursos básicos do C#, como Console.WriteLine

// Classe base (classe "pai")
class Veiculo
{
    // Propriedade para armazenar a marca do veículo
    public string Marca { get; set; }

    // Método que exibe uma mensagem ao ligar o veículo
    public void Ligar()
    {
        Console.WriteLine("Veículo ligado");
    }
}

// Classe Carro herda da classe Veiculo
// Isso significa que ela já possui a propriedade Marca e o método Ligar()
class Carro : Veiculo
{
    // Propriedade específica da classe Carro
    public int QuantidadePortas { get; set; }

    // Método específico da classe Carro
    public void Acelerar()
    {
        Console.WriteLine("Carro acelerando...");
    }
}

class Program
{
    static void Main()
    {
        // Cria um objeto chamado carro a partir da classe Carro
        Carro carro = new Carro();

        // Atribui valores às propriedades do objeto
        carro.Marca = "Toyota";
        carro.QuantidadePortas = 4;

        // Exibe os valores armazenados nas propriedades
        Console.WriteLine("Marca: " + carro.Marca);
        Console.WriteLine("Quantidade de portas: " + carro.QuantidadePortas);

        // Chama o método herdado da classe Veiculo
        carro.Ligar();

        // Chama o método da própria classe Carro
        carro.Acelerar();
    }
}