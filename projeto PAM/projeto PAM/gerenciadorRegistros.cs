using MySqlConnector;
using System;

namespace projeto_PAM
{
    internal class gerenciadorRegistros
    {
        private string connectionString = "Server=shinkansen.proxy.rlwy.net;Port=25131;Database=railway;Uid=root;Pwd=tejFfOUSypxioxyYwRaNZHiBSPUYUGIj;";

        public string resposta;

        public void TestConnection()
        {
            using var connection = new MySqlConnection(connectionString);
            try
            {
                connection.Open();
                Console.WriteLine("Conectado com sucesso!");
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");

            }
        }


        //CREATE
        public void inserirProduto()
        {
            string produto;
            string quantidade;
            string preco;

            Console.WriteLine("CADASTRANDO PRODUTO");
            using (var connection = new MySqlConnection(connectionString))
            {
                string sql = "INSERT INTO Produtos (Produto, Preço, Quantidade) VALUES (@Produto, @Preço, @Quantidade)";

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;

                    connection.Open();

                    // VALIDAÇÃO PARA O NOME DO PRODUTO
                    Console.Write("PRODUTO: ");
                    produto = Console.ReadLine();

                    while (string.IsNullOrWhiteSpace(produto))
                    {
                        Console.WriteLine("DIGITE UM NOME VALIDO PARA O PRODUTO");
                        Console.WriteLine();
                        Console.Write("PRODUTO: ");
                        produto = Console.ReadLine();
                        
                    }

                    Console.WriteLine("");
                    cmd.Parameters.AddWithValue("@Produto", produto);
                    Console.WriteLine("NOME DO PRODUTO CADASTRADO COM SUCESSO ");
                    Console.WriteLine("");

                    // VALIDAÇÃO PARA A QUANTIDADE DO PRODUTO

                    Console.Write("QUANTIDADE: ");
                    quantidade = Console.ReadLine();


                    while (string.IsNullOrWhiteSpace(quantidade))
                    {
                        Console.WriteLine("DIGITE UMA QUANTIDADE VALIDA PARA O PRODUTO");
                        Console.WriteLine("");
                        Console.Write("QUANTIDADE: ");
                        quantidade = Console.ReadLine();
                    }

                    Console.WriteLine("");
                    cmd.Parameters.AddWithValue("@Quantidade", quantidade);
                    Console.WriteLine("QUANTIDADE DO PRODUTO CADASTRADADA COM SUCESSO ");
                    Console.WriteLine("");


                    // VALIDAÇÃO PARA O PREÇO DO PRODUTO

                    Console.WriteLine("DIGITE O PREÇO DO PRODUTO SEM VIRGULA, APENAS COM PONTO");
                    Console.WriteLine("");
                    Console.Write("PREÇO: ");

                    preco = Console.ReadLine();
                    while (string.IsNullOrWhiteSpace(preco))
                    {

                       Console.WriteLine("DIGITE UM PREÇO VALIDO PARA O PRODUTO");
                       Console.WriteLine("");
                       Console.Write("PREÇO: ");
                       preco = Console.ReadLine();

                    }
                    Console.WriteLine("");
                    cmd.Parameters.AddWithValue("@Preço", preco);
                    Console.WriteLine("PREÇO DO PRODUTO CADASTRADO COM SUCESSO ");
                    Console.WriteLine("");

                    cmd.ExecuteNonQuery();
                    connection.Close();
                }

                Console.WriteLine("PRODUTO CADASTRADO COM SUCESSO!");
            }
        }








        //READ
        public void listarProdutos()
        {
            using var connection = new MySqlConnection(connectionString);
            string sql = "SELECT * FROM Produtos";
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = sql; 
                connection.Open();
                var read=cmd.ExecuteReader();
                while (read.Read())
                {
                    Console.WriteLine($"ID: {read["ID"]} - Produto: {read["Produto"]} - Preço: {read["Preço"]} - Quantidade: {read["Quantidade"]}");
                    Console.WriteLine("");
                }
                connection.Close();
            }
        }







        //UPDATE
        public void atualizarProduto()
        {
            string produto;
            string quantidade;
            string preco;
            string id;

            using var connection = new MySqlConnection(connectionString);
            string sql = "UPDATE Produtos SET Produto=@produto, Quantidade=@quantidade, Preço=@preco WHERE ID=@ID";
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = sql;
                connection.Open();

                //ID LOCALIZADOR
                Console.WriteLine("DIGITE O ID DO PRODUTO QUE DESEJA ATUALIZAR");
                id= Console.ReadLine();
                while (string.IsNullOrEmpty(id))
                {
                    Console.WriteLine("DIGITE UM ID VALIDO PARA ATUALIZAR O PRODUTO");
                    Console.WriteLine("");
                    Console.Write("ID: ");
                    id = Console.ReadLine();
                    Console.WriteLine( "");
                }


                //PRODUTO ATUALIZADO
                Console.Write("DIGITE O PRODUTO NOVO: ");
                produto = Console.ReadLine();
                Console.WriteLine("");
                    while (string.IsNullOrEmpty(produto))
                    {
                        Console.WriteLine("DIGITE UM NOME VALIDO PARA O PRODUTO");
                        Console.WriteLine("");
                        Console.Write("PRODUTO NOVO: ");
                        produto = Console.ReadLine();
                        Console.WriteLine("");
                     }

                //QUANTIDADE ATUALIZADA
                Console.Write("DIGITE A NOVA QUANTIDADE DO PRODUTO: ");
                quantidade = Console.ReadLine();
                while (string.IsNullOrEmpty(quantidade))
                {
                    Console.WriteLine("DIGITE UMA QUANTIDADE VALIDA PARA O PRODUTO");
                    Console.WriteLine("");
                    Console.Write("QUANTIDADE NOVA: ");
                    quantidade = Console.ReadLine();
                    Console.WriteLine("");
                }

                //PREÇO ATUALIZADO
                Console.Write("DIGITE O NOVO PREÇO DO PRODUTO SEM VIRGULA, APENAS COM PONTO: ");
                preco = Console.ReadLine();
                while (string.IsNullOrEmpty(preco))
                {
                    Console.WriteLine("DIGITE UM PREÇO VALIDO PARA O PRODUTO");
                    Console.WriteLine("");
                    Console.Write("PREÇO NOVO: ");
                    preco = Console.ReadLine();
                    Console.WriteLine("");
                }


                cmd.Parameters.AddWithValue("@produto", produto);
                cmd.Parameters.AddWithValue("@quantidade", quantidade);
                cmd.Parameters.AddWithValue("@preco", preco);
                cmd.Parameters.AddWithValue("@ID", id);
                
                cmd.ExecuteNonQuery();
            }
        }




        //DELETE
        public void excluirProduto()
        {
            string id;
            string sql = "DELETE FROM Produtos WHERE ID = @ID";

            using var connection = new MySqlConnection(connectionString);
            using (var cmd = connection.CreateCommand())
            {
                Console.WriteLine("DIGITE O ID DO PRODUTO QUE DESEJA EXCLUIR");
                id = Console.ReadLine();

                while (string.IsNullOrEmpty(id))
                {
                    Console.WriteLine("DIGITE UM ID VALIDO PARA EXCLUIR O PRODUTO");
                    Console.WriteLine("");
                    Console.Write("ID: ");
                    id = Console.ReadLine();
                }

                connection.Open(); 
                cmd.CommandText = sql;
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.ExecuteNonQuery();
                connection.Close();
                
            }
        }




        public void menu()
        {
            while (true)
            {
                Console.WriteLine("************************************");
                Console.WriteLine("*     Bem Vindo ao sistema CRUD    *");
                Console.WriteLine("*   Escolha uma das opções abaixo  *");
                Console.WriteLine("*                                  *");
                Console.WriteLine("* 1- Registrar um novo produto     *");
                Console.WriteLine("* 2- Listar produtos               *");
                Console.WriteLine("* 3- Atualizar registro de produto *");
                Console.WriteLine("* 4- Excluir registro de produto   *");
                Console.WriteLine("* 5- Sair do sistema               *");
                Console.WriteLine("************************************");

                string opcao = (Console.ReadLine() ?? string.Empty).Trim();

                switch (opcao)
                {
                    case "1":
                        
                        inserirProduto();
                        break;
                    case "2":
                       
                       listarProdutos();
                        break;
                    case "3":
                     
                        atualizarProduto();
                        break;
                    case "4":
                        excluirProduto();

                        break;
                    case "5":
                        Console.WriteLine("SAINDO DO SISTEMA. OBRIGADO POR TESTAR NOSSO PROJETO");
                        Console.WriteLine("GRUPO: OTAVIO, ANA DANIEL E HENZO");
                        return;
                    default:
                        Console.WriteLine("Opção inválida. Por favor, escolha uma opção válida.");
                        break;
                }
            }
        }
    }
}