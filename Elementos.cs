using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Recuperatorio;

public static class Elementos
{
    static string ruta = @"C:\Programacion II\Productos.txt";

    public static void MostrarElementos()
    {
        // Leer el fichero y construir la lista de productos
        var lines = System.IO.File.Exists(ruta) ? System.IO.File.ReadAllLines(ruta) : Array.Empty<string>();
        var productos = lines.Select(l => new Producto { Nombre = l }).ToList();

        using (var stream = new System.IO.StreamWriter(path: ruta, append: true))
        {
            // 1
            stream.WriteLine("Cantidad de productos: " + productos.Count);

            //2
            stream.WriteLine("Cantidad de productos Distintos: " + productos.Select(p => p.Nombre).Distinct().Count());

            //3
            stream.WriteLine(@"\nLista descendente:");
            foreach (var nombre in productos.OrderByDescending(p => p.Nombre).Select(p => p.Nombre))
            {
                stream.WriteLine(nombre);
            }

            //4
            var listaC = productos.Where(e =>
                e.Nombre.StartsWith("C", StringComparison.OrdinalIgnoreCase) && e.Nombre.EndsWith("a", StringComparison.OrdinalIgnoreCase));

            stream.WriteLine(@"\nProductos que comienzan con C y terminan con a:");
            foreach (var prod in listaC)
            {
                stream.WriteLine(prod.Nombre);
            }

            //5
            stream.WriteLine(@"\nPrimer producto de Lista Anterior:");
            stream.WriteLine(listaC.Select(p => p.Nombre).FirstOrDefault() ?? string.Empty);

            //6
            stream.WriteLine(@"\nLista ascendente con índice:");
            var ascendente = productos.OrderBy(p => p.Nombre).Select(p => p.Nombre).ToList();

            for (int i = 0; i < ascendente.Count; i++)
            {
                stream.WriteLine($"{i} - {ascendente[i]}");
            }
        }
    }

    public class Producto
    {
        public string Nombre { get; set; }
    }
}
