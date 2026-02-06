using System;
using System.Collections.Generic;
using Mercadito_UTM.src.core._entidades;
using Mercadito_UTM.src.core._use_casos;

namespace Mercadito_UTM.src.aplicación
{
    public class InMemoryArticuloRepository : IArticuloRepository
    {
        private readonly List<Articulo> _articulos;
        private readonly Random _random;

        public InMemoryArticuloRepository()
        {
            _articulos = new List<Articulo>();
            _random = new Random();
            // Populate with initial mock data
            for (int i = 1; i <= 50; i++)
            {
                _articulos.Add(new Articulo
                {
                    Nombre = $"Articulo {i}",
                    Precio = (decimal)(_random.NextDouble() * 1000),
                    Sku = $"SKU{i:D3}",
                    Stock = _random.Next(0, 100),
                    Marca = $"Marca {(char)('A' + _random.Next(0, 26))}"
                });
            }
        }

        public List<Articulo> GetArticulos()
        {
            return new List<Articulo>(_articulos); // Return a copy to prevent external modification
        }

        public void AddArticulo(Articulo articulo)
        {
            _articulos.Add(articulo);
        }
    }
}