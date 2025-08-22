using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class ControlAutor
    {
        private Autor autor;

        public ControlAutor()
        {
            autor = new Autor();       
        }//Fim do Control

        public ControlAutor(int codigo, string nome, string nacionalidade)
        {
            autor= new Autor(codigo, nome, nacionalidade);
        }//Fim do Construtor

        public void Imprimir()
        {
            Console.WriteLine(autor.Imprimir());
        }//Fim do Imprimir

        public void Atualizar(int opcao, string dado)
        {
            switch(opcao)
            {
                case 1:
                    this.autor.ModificarNome = dado;
                    Console.WriteLine("Nome atualizado com sucesso!!!");
                    break;
                case 2:
                    this.autor.ModificarNacionalidade= dado;
                    Console.WriteLine("Nacionalidade atualizada com sucesso!!!");
                    break;
                default:
                    Console.WriteLine("Opção não é válida!");
                    break;
            }//Fim do switch/escolha
        }//Fim do Atualizar
    }//Fim da Classe
}//Fim do Projeto
