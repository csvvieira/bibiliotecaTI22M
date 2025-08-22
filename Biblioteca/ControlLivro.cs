using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class ControlLivro
    {
        //Variáveis que se conectam
        private Livro livro;

        public ControlLivro()
        {
            this.livro = new Livro();//Conecta as classes
        }//Fim do Construtor

        public ControlLivro(int codigo, long isbn, string titulo, DateTime ano, string editora, int codigoCategoria)
        {
            this.livro = new Livro(codigo, isbn, titulo, ano, editora, codigoCategoria);
        }//Fim do Construtor

        public void Imprimir()
        {
            Console.WriteLine(this.livro.Imprimir());
        }//Fim do Imprimir

        //Método Atualizar
        public void Atualizar(int opcao, string dado)
        {
            switch(opcao)
            {
                case 1:
                    this.livro.ModificarTitulo = dado;
                    Console.WriteLine("Dado Atualizado Com Sucesso!");
                    break;
                case 2:
                    this.livro.ModificarData = Convert.ToDateTime(dado);
                    Console.WriteLine("Dado Atualizado Com Sucesso!");
                    break;
                case 3:
                    this.livro.ModificarEditora = dado;
                    Console.WriteLine("Dado Atualizado Com Sucesso!");
                    break;
                case 4:
                    this.livro.ModificarCodigoCategoria = Convert.ToInt32(dado);
                    Console.WriteLine("Dado Atualizado Com Sucesso!");
                    break;
                default:
                    Console.WriteLine("Não é possível atualizar esse dado! Código Errado!");
                    break;
            }//Fim do switch
        }//Fim do Atualizar
    }//Fim da Classe
}//Fim do Projeto
