using Mercadito_UTM.src.core._entidades;
using Mercadito_UTM.src.core._use_casos;
using System.Collections.Generic;

namespace Mercadito_UTM.src.aplicación
{
    public class CrearProducto : ICrearProducto
    {
        private readonly IArticuloRepository _articuloRepository;

        public CrearProducto(IArticuloRepository articuloRepository)
        {
            _articuloRepository = articuloRepository;
        }

        public void Ejecutar(Articulo articulo)
        {
            _articuloRepository.AddArticulo(articulo);
        }
    }
}