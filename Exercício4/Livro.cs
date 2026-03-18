using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Exercício4
{
    class Livro
    {
        public int Codigo;
        public string Titulo;
        public string Autor;
        public int Quantidade;

        //Método para mostrar dados do livro
        public void dadosLivro()
        {
            Console.WriteLine("-----------------------");
            Console.WriteLine("Dados do Livro :");
            Console.WriteLine("");
            Console.WriteLine("Título: " + Titulo);
            Console.WriteLine("Autor: " + Autor);
            Console.WriteLine("Livros disponiveis: " + Quantidade);
            Console.WriteLine("Código do Livro: " + Codigo);
        }

        //Metodo emprestar livro
        public bool emprestimoLivro(int emprestimo)
        {
            if (emprestimo <= 0)
            {
                Console.WriteLine("Quantidade de livros indisponíveis!");
                return false;
            }
            if (Quantidade < emprestimo)
            {
                Console.WriteLine("Quantidade de livros pedidos inacessíveis");
                return false;
            }
            else 
            {
                Quantidade = Quantidade - emprestimo;
                Console.WriteLine("Parabéns você conseguiu!");
                return true;
            }
        }

        public bool devolverLivro(int quantidade)
        {
            if (quantidade <= 0)
            {
                Console.WriteLine("Quantidade inválida!");
                return false;
            }

            Quantidade = Quantidade + quantidade;
            Console.WriteLine("Livro devolvido!");
            return true;
        }


    }
}
