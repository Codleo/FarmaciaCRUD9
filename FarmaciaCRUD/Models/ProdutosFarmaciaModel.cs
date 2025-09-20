namespace FarmaciaCRUD.Models
{
    public class ProdutosFarmaciaModel
    {
        public int id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public int QuantidadeEmEstoque { get; set; }
        public int CodigoTipoUnidade { get; set; }
        public string Observacao { get; set; } = string.Empty;
    }
}
