using ControleDeProdutos.Entities;
using ControleDeProdutos.Enums;
using ControleDeProdutos.Repositories;
using System.Globalization;


namespace ControleDeProdutos.Controllers {

    /// <summary>
    /// Classe controladora para capturar os dados do produto informado pelo usuário e enviá-lo para o reposítório.
    /// </summary>
    public class ProdutoController {

        public void CadastrarProduto() {

            var produto = new Produto();

            Console.WriteLine("\n===== CADASTRO DE PRODUTOS =====\n");

            Console.Write("\nNOME..........................: ");
            produto.Nome = Console.ReadLine() ?? string.Empty;

            Console.Write("\nPREÇO.........................: ");
            produto.Preco = decimal.Parse(Console.ReadLine() ?? string.Empty, CultureInfo.InvariantCulture);

            Console.Write("\nQUANTIDADE....................: ");
            produto.Quantidade = int.Parse(Console.ReadLine() ?? string.Empty);

            Console.WriteLine("\nCATEGORIAS:\n \n(1) INFORMATICA \n(2) ELETRONICOS \n(3) VESTUARIO \n(4) LIVRARIA \n(5) OUTROS");
            Console.Write("\nCATEGORIA.....................: ");
            produto.Categoria = Enum.Parse<Categoria>(Console.ReadLine() ?? string.Empty);


            var produtoRepository = new ProdutoRepository();
            produtoRepository.Inserir(produto);

            Console.WriteLine("\nPRODUTO CADASTRADO COM SUCESSO!");


        }
    }
}
