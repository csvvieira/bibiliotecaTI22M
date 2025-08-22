using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class Categoria
    {
        //Declarei as variáveis
        private int codigo;
        private string descricao;
         
        public Categoria()
        {
            this.codigo = 0;
            this.descricao = "";
        }//Fim do Construtor

        public Categoria(int codigo, string descricao)
        {
            this.codigo = codigo;
            this.descricao = descricao;
        }//Fim do Construtor Categoria

        //Métodos GET's e SET's
        public int ModificarCodigo
        {
            get { return this.codigo; }
            set { this.codigo = value; }
        }//Fim do ModificarCodigo

        public string ModificarDescricao
        {
            get { return this.descricao; }
            set { this.descricao = value;}
        }//Fim do ModificarDescricao

        public string Imprimir()
        {
            return "\nCódigo: " + ModificarCodigo +
                   "\nDescrição: " + ModificarDescricao;
        }//Fim do Imprimir
    }//Fim da Classe
}//Fim do Projeto
