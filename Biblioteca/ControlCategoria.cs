using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class ControlCategoria
    {
        private Categoria categoria;

        public ControlCategoria()
        {
            categoria = new Categoria();
        }//Fim do Construtor

        public ControlCategoria(int codigo, string descricao)
        { 
            categoria = new Categoria(codigo, descricao);
        }//Fim do Construtor

        public void Imprimir()
        {
            Console.WriteLine(categoria.Imprimir());
        }//Fim do Imprimir

        public void Atualizar(string categoria)
        {
            this.categoria.ModificarDescricao = categoria;
        }//Fim do Atualizar
    }//Fim da Classe
}//Fim do Projeto
