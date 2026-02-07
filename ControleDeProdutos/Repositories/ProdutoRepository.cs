
using ControleDeProdutos.Entities;
using Dapper;
using Microsoft.Data.SqlClient;

namespace ControleDeProdutos.Repositories {

    /// <summary>
    /// Repositório para acesso a banco de dados e execução de operações com a tabela de Produto.
    /// </summary>
    public class ProdutoRepository {

        public void Inserir(Produto produto) {

            var connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BDAula03;Integrated Security=True;";

            using (var connection = new SqlConnection(connectionString)) {

                var query = """
                        INSERT INTO PRODUTOS (NOME, PRECO, QUANTIDADE, CATEGORIA)
                        VALUES (@NOME, @PRECO, @QUANTIDADE, @CATEGORIA)
                        """;

                connection.Execute(query, new {
                    @NOME = produto.Nome,
                    @PRECO = produto.Preco,
                    @QUANTIDADE = produto.Quantidade,
                    @CATEGORIA = produto.Categoria.ToString()
                });
            }


        }

    }
}
