using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    class ControlMenu
    {
        //Declarar a variável que representará as classes control
        private ControlLivro controleLivro;
        private ControlAutor controleAutor;
        private ControlCategoria controleCategoria;
        private int opcaoPrincipal;
        private int opcaoGeral;

        public ControlMenu()
        { 
            controleLivro = new ControlLivro();
            controleAutor = new ControlAutor();
            controleCategoria = new ControlCategoria();
        }//Fim do Construtor

        //Métodos GET´s e SET´s
        public int ModificarOpcaoPrincipal
        {
            get { return opcaoPrincipal; }
            set { opcaoPrincipal= value; }
        }//Fim do ModificarOpcaoPrincipal

        public int ModificarOpcaoGeral
        {
            get { return opcaoGeral; }
            set { opcaoGeral= value; }
        }//Fim do ModificarOpcaoGeral

        //Mostrar Menu
        public void MostrarMenu()
        {
            Console.Clear();//Limpar o Console
            Console.WriteLine("\n\n Menu Principal \n\n" + "Escolha uma das opções abaixo: " + "\n0. Sair" + "\n1. Livro" + "\n2. Autor" + "\n3. Categoria");
            ModificarOpcaoPrincipal = Convert.ToInt32(Console.ReadLine());
        }//Fim do MostrarMenu

        public void ExecutarMenuPrincipal()
        {
            //Mostrar Menu - Chamar o método do menu
            do
            {
                MostrarMenu();
                switch (ModificarOpcaoPrincipal)
                {
                    case 0:
                        Console.WriteLine("Obrigado!");
                        break;//Fim de cada caso
                    case 1:
                        Console.WriteLine("Livro");
                        ExecutarLivro();
                        break;
                    case 2:
                        Console.WriteLine("Autor");
                        ExecutarAutor();
                        break;
                    case 3:
                        Console.WriteLine("Categoria");
                        ExecutarCategoria();
                        break;
                    default:
                        Console.WriteLine("Opção Inválida!");
                        break;
                }//Fim do Escolha
            } while (ModificarOpcaoPrincipal != 0);//Fim do While
        }//Fim do ExecutarMenuPrincipal

        public void MenuGeral()
        {
            Console.WriteLine("\n\n Escolha uma das opções do CRUD" + "\n0. Voltar ao menu anterior" + "\n1. Cadastrar" + "\n2. Consultar" + "\n3. Atualizar" + "\n4. Excluir");
            ModificarOpcaoGeral = Convert.ToInt32(Console.ReadLine());// Coleto a opção do usuário
        }//Fim do MenuGeral

        public void ExecutarLivro()
        {
            do
            {
                Console.WriteLine("\n\nMenu Livro\n\n");
                MenuGeral();//Escolher a opção correta
                switch (ModificarOpcaoGeral)
                {
                    case 0:
                        Console.WriteLine("Voltar ao menu anterior");
                        break;
                    case 1:
                        Console.WriteLine("\nCadastrar\n");
                        //Pegar os dados do livro
                        Console.WriteLine("\nInforme o Código do livro: ");
                        int codigo = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("\nInforme o ISBN do livro: ");
                        long isbn = Convert.ToInt64(Console.ReadLine());

                        Console.WriteLine("\nInforme o Título do livro: ");
                        string titulo = Console.ReadLine();

                        Console.WriteLine("\nInforme a Data de Lançamento do livro: ");
                        DateTime ano = Convert.ToDateTime(Console.ReadLine());

                        Console.WriteLine("\nInforme a Editora do livro: ");
                        string editora = Console.ReadLine();

                        Console.WriteLine("\nInforme a Categoria do livro: ");
                        int codigoCategoria = Convert.ToInt32(Console.ReadLine());
                        //Chamar o livro
                        this.controleLivro = new ControlLivro(codigo, isbn, titulo, ano, editora, codigoCategoria);
                        //Finaliza
                        Console.WriteLine("Cadastrado com sucesso!!!");
                        break;
                    case 2:
                        Console.WriteLine("\nConsultar\n");
                        //Chamar os dados do livro
                        this.controleLivro.Imprimir();
                        break;
                    case 3:
                        Console.WriteLine("\nAtualizar\n");
                        Console.WriteLine("\nInforme qual dos campos abaixo você deseja atualizar: " + "\n1. Título" + "\n2. Ano" + "\n3. Editora" + "\n4. Categoria");
                        int opcao = Convert.ToInt32(Console.ReadLine());
                        //Coletando o dado para atualizar
                        Console.WriteLine("Informe o novo dado: ");
                        string dado = Console.ReadLine();
                        //Atualizando...
                        this.controleLivro.Atualizar(opcao, dado);
                        break;
                    case 4:
                        Console.WriteLine("\nExcluir\n");
                        this.controleLivro = new ControlLivro();//Zerando todos os dados - Exclui
                        Console.WriteLine("Dado Excluído com Sucesso!!!");
                        break;
                    default:
                        Console.WriteLine("Opção escolhida não é válida, tente novamente!");
                        break;
                }//Fim do Switch
            }while(ModificarOpcaoGeral != 0);//Fim da Repetição
        }//Fim do ExecutarLivro

        public void ExecutarAutor()
        {
            do
            {
                Console.WriteLine("\n\nMenu Autor\n\n");
                MenuGeral();//Mostrar Menu
                switch(ModificarOpcaoGeral)
                {
                    case 0:
                        Console.WriteLine("Voltar ao menu principal");
                        break;
                    case 1:
                        Console.WriteLine("\nCadastrar Autor\n");
                        //Coletando os dados
                        Console.WriteLine("Informe o código: ");
                        int codigo = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Informe o nome do autor: ");
                        string nome = Console.ReadLine();
                        Console.WriteLine("Informe a sua nacionalidade: ");
                        string nacionalidade = Console.ReadLine();
                        //Criar o construtor
                        this.controleAutor = new ControlAutor(codigo, nome, nacionalidade);
                        Console.WriteLine("Cadastrado com sucesso!!!");
                        break;
                    case 2:
                        Console.WriteLine("\nConsultar Autor\n");
                        this.controleAutor.Imprimir();
                        break;
                    case 3:
                        Console.WriteLine("\nAtualizar\n");
                        Console.WriteLine("Informe o que deseja atualizar: " + "\n1. Nome" + "\n2. Nacionalidade");
                        int opcao = Convert.ToInt32(Console.ReadLine());
                        //Pegar o novo dado
                        Console.WriteLine("Informe o novo dado: ");
                        string dado = Console.ReadLine();
                        //Executar a operação
                        this.controleAutor.Atualizar(opcao, dado);
                        break;
                    case 4:
                        Console.WriteLine("\nExcluir\n");
                        this.controleAutor = new ControlAutor();
                        Console.WriteLine("Excluído!!!");
                        break;
                    default:
                        Console.WriteLine("Opção escolhida não é válida, tente novamente!");
                        break;
                }//Fim do switch/escolha
            }while(ModificarOpcaoGeral != 0);//Fim da repetição
        }//Fim do ExecutarAutor

        public void ExecutarCategoria()
        {
            do
            {
                Console.WriteLine("\n\nMenu Categoria\n\n");
                MenuGeral();//Mostrar Menu
                switch(ModificarOpcaoGeral)
                {
                    case 1:
                        Console.WriteLine("\nCadastrar Categoria\n");
                        //Coletando os dados
                        Console.WriteLine("Informe o código: ");
                        int codigo = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Informe a descrição: ");
                        string descricao = Console.ReadLine();
                        //Criar o construtor
                        this.controleCategoria = new ControlCategoria(codigo, descricao);
                        Console.WriteLine("Cadastrado com sucesso!!!");
                        break;
                    case 2:
                        Console.WriteLine("\nConsultar Categoria\n");
                        this.controleCategoria.Imprimir();
                        break;
                    case 3:
                        Console.WriteLine("\nAtualizar Categoria\n");
                        Console.WriteLine("Informe o novo título da categoria: ");
                        string categoria = Console.ReadLine();
                        //Executando o método
                        this.controleCategoria.Atualizar(categoria);
                        Console.WriteLine("Atualizado com sucesso!!!");
                        break;
                    case 4:
                        Console.WriteLine("\nExcluir\n");
                        this.controleCategoria = new ControlCategoria();
                        Console.WriteLine("Excluído!!!");
                        break;
                    default:
                        Console.WriteLine("Opção escolhida não é válida, tente novamente!");
                        break;
                }//Fim do switch/escolha
            } while(ModificarOpcaoGeral != 0);//Fim da repetição
        }//Fim do ExecutarCategoria
    }//Fim da Classe
}//Fim do Projeto
