using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class Livro
    {
        //Variável global
        //Encapsulamento
        private int codigo;
        private long isbn;
        private string titulo;
        private DateTime anoLancamento;
        private string editora;
        private int codigoCategoria;
        
        //Primeiro Grande Método - Método Construtor
        //Instancia as váriaveis na memória do equipamento
        public Livro()
        {
            ModificarCodigo = 0;
            ModificarIsbn = 0;
            ModificarTitulo = "";
            ModificarData = new DateTime();
            ModificarEditora = "";
            ModificarCodigoCategoria = 0;
        }//Fim do construtor

        public Livro(int codigo, long isbn, string titulo, DateTime anoLancamento, string editora, int codigoCategoria)
        {
            ModificarCodigo = codigo;
            ModificarIsbn = isbn;
            ModificarTitulo = titulo;
            ModificarData = anoLancamento;
            ModificarEditora = editora;
            ModificarCodigoCategoria = codigoCategoria;
        }//Fim do construtor

        //Métodos GETs e SETs
        //Métodos de acesso e modificação
        public int ModificarCodigo 
        {
            get
            {
                return this.codigo;
            }//Fim do GET
            set
            {
                this.codigo = value;
            }//Fim do SET
        }//Fim do ModificarCodigo

        public long ModificarIsbn
        {
            get { return this.isbn; }//Fim do GET
            set { this.isbn = value; }//Fim do SET
        }//Fim do ModificarIsbn

        public string ModificarTitulo
        {
            get { return this.titulo; }
            set { this.titulo = value; }
        }//Fim do ModificarTitulo

        public DateTime ModificarData
        {
            get { return this.anoLancamento; }
            set { this.anoLancamento = value; }
        }//Fim do ModificarData

        public string ModificarEditora
        {
            get { return this.editora; }
            set { this.editora = value; }
        }//Fim do ModificarEditora

        public int ModificarCodigoCategoria
        {
            get { return this.codigoCategoria; }
            set { this.codigoCategoria = value; }
        }//Fim do ModificarCodigoCategoria

        public string Imprimir()
        {
            return "\nCódigo: " + ModificarCodigo +
                   "\nISBN: " + ModificarIsbn +
                   "\nTítulo: " + ModificarTitulo +
                   "\nData: " + ModificarData +
                   "\nEditora: " + ModificarEditora +
                   "\nCategoria: " + ModificarCodigoCategoria;
        }//Fim do Imprimir
    }//Fim da classe
}//Fim do projeto
