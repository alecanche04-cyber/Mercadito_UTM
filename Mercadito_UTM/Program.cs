using System;
using System.Collections.Generic;
using System.Linq;
using Mercadito_UTM.src.aplicación;
using Mercadito_UTM.src.core._entidades;
using Mercadito_UTM.src.core._use_casos;

// 1. Instantiate the repository
IArticuloRepository articuloRepository = new InMemoryArticuloRepository();

// 2. Instantiate the use cases with the injected repository
IConsultarProductos consultarProductosUseCase = new ConsultarProductos(articuloRepository);
ICrearProducto crearProductoUseCase = new CrearProducto(articuloRepository);

// 3. Create 25 new random articles
Console.WriteLine("--- Creando 25 nuevos articulos aleatorios ---");
var random = new Random();
for (int i = 0; i < 25; i++)
{
    Articulo nuevoArticulo = new Articulo
    {
        Nombre = $"Articulo Generado {Guid.NewGuid().ToString().Substring(0, 5)}",
        Precio = (decimal)(random.NextDouble() * 500) + 10.0m, // Price between 10.0 and 510.0
        Sku = $"GEN{i:D2}{random.Next(100, 999)}",
        Stock = random.Next(1, 200),
        Marca = $"Marca Aleatoria {(char)('A' + random.Next(0, 26))}"
    };
    crearProductoUseCase.Ejecutar(nuevoArticulo);
    // Console.WriteLine($"Articulo '{nuevoArticulo.Nombre}' creado."); // Optional: uncomment to see each creation
}
Console.WriteLine("25 nuevos articulos aleatorios creados.");

// 4. Ejecutar el caso de uso para obtener todos los artículos (including the newly created ones)
List<Articulo> todosLosArticulos = consultarProductosUseCase.Ejecutar();

// 5. Seleccionar 25 artículos de manera aleatoria from the entire collection
List<Articulo> articulosSeleccionados = todosLosArticulos.OrderBy(x => random.Next()).Take(25).ToList();

// 6. Desplegar los artículos en la consola
Console.WriteLine("\n-------------------------------------------------------------------------------------------------");
Console.WriteLine("| {0,-30} | {1,-15} | {2,-15} | {3,-10} | {4,-15} |", "Nombre", "Precio", "SKU", "Stock", "Marca");
Console.WriteLine("-------------------------------------------------------------------------------------------------");

foreach (var articulo in articulosSeleccionados)
{
    Console.WriteLine("| {0,-30} | {1,-15:C} | {2,-15} | {3,-10} | {4,-15} |", articulo.Nombre, articulo.Precio, articulo.Sku, articulo.Stock, articulo.Marca);
}

Console.WriteLine("-------------------------------------------------------------------------------------------------");
