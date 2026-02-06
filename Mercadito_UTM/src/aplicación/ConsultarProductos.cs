using System.Collections.Generic;
using Mercadito_UTM.src.core._entidades;
using Mercadito_UTM.src.core._use_casos;

namespace Mercadito_UTM.src.aplicación
{
    public class ConsultarProductos : IConsultarProductos
    {
        private readonly IArticuloRepository _articuloRepository;

        public ConsultarProductos(IArticuloRepository articuloRepository)
        {
            _articuloRepository = articuloRepository;
        }

        public List<Articulo> Ejecutar()
        {
            return _articuloRepository.GetArticulos();
        }
    }
}