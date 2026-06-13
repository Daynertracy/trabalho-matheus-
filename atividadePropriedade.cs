using System; // Importa funcionalidades básicas do C#

class Funcionario
{
    // Campo privado que armazenará o salário real
    // Como é private, só pode ser acessado dentro da própria classe
    private decimal salario;

    // Propriedade automática para Nome
    // get = permite ler o valor
    // set = permite alterar o valor
    public string Nome { get; set; }

    // Propriedade automática para Cargo
    public string Cargo { get; set; }

    // Propriedade Salario
    public decimal Salario
    {
        // Retorna o valor armazenado no campo salario
        get
        {
            return salario;
        }

        // Executa quando alguém tenta definir um salário
        set
        {
            // Se o salário for menor que R$ 1.412,00
            if (value < 1412)
            {
                salario = 1412;
            }
            // Se o salário for maior que R$ 40.000,00
            else if (value > 40000)
            {
                salario = 40000;
            }
            // Se estiver dentro do intervalo permitido
            else
            {
                salario = value;
            }
        }
    }
}

class Program
{
    static void Main()
    {
        // Cria um objeto da classe Funcionario
        Funcionario funcionario = new Funcionario();

        // Define nome e cargo
        funcionario.Nome = "João";
        funcionario.Cargo = "Analista";

        // Tenta definir um salário abaixo do mínimo
        funcionario.Salario = 1000;

        Console.WriteLine("Teste salário abaixo do mínimo:");
        Console.WriteLine("Nome: " + funcionario.Nome);
        Console.WriteLine("Cargo: " + funcionario.Cargo);
        Console.WriteLine("Salário: R$ " + funcionario.Salario);

        Console.WriteLine();

        // Tenta definir um salário acima do máximo
        funcionario.Salario = 50000;

        Console.WriteLine("Teste salário acima do máximo:");
        Console.WriteLine("Nome: " + funcionario.Nome);
        Console.WriteLine("Cargo: " + funcionario.Cargo);
        Console.WriteLine("Salário: R$ " + funcionario.Salario);
    }
}