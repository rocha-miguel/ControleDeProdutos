
using ControleDeProdutos.Enums;

namespace ControleDeProdutos.Entities {

    /// <summary>
    /// Classe de entidade para modelagem de produto.
    /// </summary>
    public class Produto {
        private const double V = 0.0;

        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public decimal Preco { get; set; } = 0.0m;

        public int Quantidade { get; set; } = 0;

        public Categoria Categoria { get; set; }

    }
}
