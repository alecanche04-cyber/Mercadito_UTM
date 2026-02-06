namespace Mercadito_UTM.src.core._entidades
{
    public class Articulo
    {
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public string Sku { get; set; } = string.Empty;
        public int Stock { get; set; }
        public string Marca { get; set; } = string.Empty;
    }
}