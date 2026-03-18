using Exercício4;
using System.Drawing;

internal class Program
{
    private static void Main(string[] args)
    {
        Biblioteca leitura = new Biblioteca();
        int opcao = 0;

        while (opcao != 6)
        {
            Console.WriteLine("-----------------------");
            Console.WriteLine("==== Biblioteca Leitura ====");
            Console.WriteLine("1 - Cadastrar Livro");
            Console.WriteLine("2 - Emprestar Livro");
            Console.WriteLine("3 - Devolver Livro");
            Console.WriteLine("4 - Listar Livros");
            Console.WriteLine("5 - Remover Livro");
            Console.WriteLine("6 - Sair");
            Console.Write("Escolha: ");

            opcao = int.Parse(Console.ReadLine());
            Console.WriteLine();

            switch (opcao)
            {
                case 1:
                    Console.Write("Título do Livro: ");
                    string titulo = Console.ReadLine();

                    Console.Write("Autor do Livro: ");
                    string autor = Console.ReadLine();

                    Console.Write("Quantidade do Livro: ");
                    int quantidade = int.Parse(Console.ReadLine());

                    Console.Write("Código do Livro: ");
                    int codigo = int.Parse(Console.ReadLine());

                    leitura.CadastrarLivro(titulo, autor, codigo, quantidade);
                    Console.WriteLine("Livro cadastrado com sucesso!");
                    break;

                case 2:
                    Console.Write("Código do livro: ");
                    codigo = int.Parse(Console.ReadLine());

                    Livro emprestar = leitura.BuscarLivro(codigo);

                    if (emprestar != null)
                    {
                        Console.Write("Quantidade para emprestar: ");
                        int emprestimo = int.Parse(Console.ReadLine());

                        if (emprestar.emprestimoLivro(emprestimo))
                        {
                            Console.WriteLine("Livro emprestado com sucesso!");
                        }
                        else
                        {
                            Console.WriteLine("Livro não emprestado!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Livro não encontrado!");
                    }
                    break;
                case 3:
                    Console.Write("Código do livro: ");
                    codigo = int.Parse(Console.ReadLine());

                    Livro devolver = leitura.BuscarLivro(codigo);

                    if (devolver != null)
                    {
                        Console.Write("Quantidade para devolver: ");
                        int quantidadeDevolver = int.Parse(Console.ReadLine());

                        if (devolver.devolverLivro(quantidadeDevolver))
                            Console.WriteLine("Devolução realizada com sucesso!");
                        else
                            Console.WriteLine("Não foi possível devolver o livro!");
                    }
                    else
                    {
                        Console.WriteLine("Livro não encontrado!");
                    }
                    break;

                case 4:
                    leitura.ListarLivro();
                    Console.WriteLine();
                    break;
                case 5:
                    Console.Write("Código do livro a remover: ");
                    int codigoRemover = int.Parse(Console.ReadLine());

                    leitura.RemoverLivro(codigoRemover);
                    Console.WriteLine();
                    break;
            }
        }
    }
}

