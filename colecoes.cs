using System;
using System.Collections.Generic;
using System.Linq;

// Classe para exemplo
public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public double Preco { get; set; }

    public Produto(int id, string nome, double preco)
    {
        Id = id;
        Nome = nome;
        Preco = preco;
    }

    public override string ToString()
    {
        return $"{Id} - {Nome}: R${Preco:F2}";
    }
}

// Demonstração de coleções
class Program
{
    static void Main()
    {
        // 1. List<T> - Lista dinâmica
        List<string> nomes = new List<string>();
        nomes.Add("Ana");
        nomes.Add("Bruno");
        nomes.Add("Carla");

        Console.WriteLine("Lista de nomes:");
        foreach (string nome in nomes)
        {
            Console.WriteLine(nome);
        }

        // 2. List com objetos
        List<Produto> produtos = new List<Produto>();
        produtos.Add(new Produto(1, "Notebook", 2500.00));
        produtos.Add(new Produto(2, "Mouse", 50.00));
        produtos.Add(new Produto(3, "Teclado", 120.00));

        Console.WriteLine("\nProdutos:");
        produtos.ForEach(p => Console.WriteLine(p));

        // 3. Dictionary<TKey, TValue> - Dicionário chave-valor
        Dictionary<int, Produto> dicionarioProdutos = new Dictionary<int, Produto>();

        foreach (var produto in produtos)
        {
            dicionarioProdutos.Add(produto.Id, produto);
        }

        Console.WriteLine("\nBuscando produto por ID:");
        Produto produtoBuscado = dicionarioProdutos[2];
        Console.WriteLine(produtoBuscado); // Mouse

        // 4. Queue<T> - Fila (FIFO - First In, First Out)
        Queue<string> filaAtendimento = new Queue<string>();

        filaAtendimento.Enqueue("Cliente 1");
        filaAtendimento.Enqueue("Cliente 2");
        filaAtendimento.Enqueue("Cliente 3");

        Console.WriteLine("\nAtendendo fila:");
        while (filaAtendimento.Count > 0)
        {
            Console.WriteLine($"Atendendo: {filaAtendimento.Dequeue()}");
        }

        // 5. Stack<T> - Pilha (LIFO - Last In, First Out)
        Stack<string> pilhaLivros = new Stack<string>();

        pilhaLivros.Push("Livro 1");
        pilhaLivros.Push("Livro 2");
        pilhaLivros.Push("Livro 3");

        Console.WriteLine("\nDesempilhando livros:");
        while (pilhaLivros.Count > 0)
        {
            Console.WriteLine($"Removendo: {pilhaLivros.Pop()}");
        }

        // 6. LINQ - Consultas em coleções
        Console.WriteLine("\nProdutos com preço > 100:");

        var produtosCaros = produtos.Where(p => p.Preco > 100);

        foreach (var p in produtosCaros)
        {
            Console.WriteLine(p);
        }
    }
}


