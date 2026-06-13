using System; // Permite usar comandos como Console.WriteLine
using System.Collections.Generic; // Necessário para usar List

class Agenda
{
    // Lista privada que armazenará os contatos
    // private significa que só a própria classe Agenda pode acessá-la
    private List<string> contatos = new List<string>();

    // Método para adicionar um contato à lista
    public void AdicionarContato(string nome)
    {
        contatos.Add(nome);
    }

    // Método para remover um contato da lista
    public void RemoverContato(string nome)
    {
        // Verifica se o contato existe antes de remover
        if (contatos.Contains(nome))
        {
            contatos.Remove(nome);
            Console.WriteLine(nome + " foi removido da agenda.");
        }
        else
        {
            Console.WriteLine(nome + " não foi encontrado.");
        }
    }

    // Método para exibir todos os contatos
    public void ExibirContatos()
    {
        Console.WriteLine("\nLista de Contatos:");

        // Percorre a lista exibindo cada contato numerado
        for (int i = 0; i < contatos.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + contatos[i]);
        }

        // Exibe a quantidade total de contatos
        Console.WriteLine("\nTotal de contatos: " + contatos.Count);
    }
}

class Program
{
    static void Main()
    {
        // Cria um objeto da classe Agenda
        Agenda agenda = new Agenda();

        // Adiciona contatos à agenda
        agenda.AdicionarContato("João");
        agenda.AdicionarContato("Maria");
        agenda.AdicionarContato("Pedro");

        // Remove um contato
        agenda.RemoverContato("Maria");

        // Exibe a lista final de contatos
        agenda.ExibirContatos();
    }
}