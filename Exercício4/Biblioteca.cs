using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Exercício4
{
    class Biblioteca
    {
        public List<Livro> Livros = new List<Livro>();

        //Cadastro do Livro
        public void CadastrarLivro(String titulo, String autor, int codigo, int quantidade)
        {
            Livro novoLivro = new Livro();
            novoLivro.Titulo = titulo;
            novoLivro.Autor = autor;
            novoLivro.Codigo = codigo;
            novoLivro.Quantidade = quantidade;

            Livros.Add(novoLivro);//Adicionando um novo livro a Lista de Livros
        }

        public void ListarLivro()
        {
            if (Livros.Count == 0)
            {
                Console.WriteLine("Nenhum livro cadastrado.");
                Console.WriteLine("----------------------------");
            }
            else
            {
                foreach (Livro livro in Livros)
                {
                    livro.dadosLivro();
                }
            }
        }

        // Buscar Livro pelo código
        public Livro BuscarLivro(int codigo)
        {
            return Livros.Find(c => c.Codigo == codigo);
        }

        // Remover Livro
        public void RemoverLivro(int codigo)
        {
            Livro livro = BuscarLivro(codigo);

            if (livro != null)
            {
                Livros.Remove(livro);
                Console.WriteLine("Livro removido com sucesso!");
            }
            else
            {
                Console.WriteLine("Livro não encontrado.");
            }
        }

    }
}
