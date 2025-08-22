using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class Autor
    {
       //Declarar as Variáveis
       private int codigo;
       private string nome;
       private string nacionalidade;

        //Método Construtor
        public Autor()
        {
            this.codigo = 0;
            this.nome = "";
            this.nacionalidade = "";
        }//Fim do Construtor

        public Autor(int codigo, string nome, string nacionalidade)
        {
            this.codigo = codigo;
            this.nome = nome;  
            this.nacionalidade = nacionalidade;
        }//Fim do Construtor

        //Métodos GET's e SET's
        public int ModificarCodigo
        {
            get { return this.codigo; }
            set { this.codigo = value; }
        }//Fim do ModificarCodigo

        public string ModificarNome
        {
            get { return this.nome; }
            set { this.nome = value; }  
        }//Fim do ModificarNome

        public string ModificarNacionalidade
        {
            get { return this.nacionalidade; }
            set { this.nacionalidade = value; }
        }//Fim do ModificarNacionalidade

        public string Imprimir()
        {
            return "\nCódigo: " + ModificarCodigo +
                   "\nNome: " + ModificarNome +
                   "\nNacionalidade: " + ModificarNacionalidade;
        }//Fim do Imprimir
    }//Fim da Classe
}//Fim do Projeto
