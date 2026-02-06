using System.Collections.Generic;
using Mercadito_UTM.src.core._entidades;

namespace Mercadito_UTM.src.core._use_casos
{
    public interface IArticuloRepository
    {
        List<Articulo> GetArticulos();
        void AddArticulo(Articulo articulo);
    }
}