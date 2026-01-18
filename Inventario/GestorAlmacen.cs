namespace Inventario;

public static class GestorAlmacen
{
    
    /// <summary>
    /// carga los productos iniciales del inventario
    /// </summary>
    /// <returns>devuelve los productos</returns>
    public static List<Producto> Cargar()
    {
        List<Producto> productos = new List<Producto>();
      
        productos.Add(new Producto(1, "pantalla", 119.99m, 5,EstadoProducto.ACtivo));
        productos.Add(new Producto(2, "Raton estetico", 56.05m, 90,EstadoProducto.Descatalogado));
        productos.Add(new Producto(3, "teclado colores supuper pro", 19999.99m, 1,EstadoProducto.FueraStock));
        
        return productos;
    }
    
    /// <summary>
    /// simula el guardado de los productos 
    /// </summary>

    public static void Guardar(List<Producto> lista)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("inventario guardado");
            Console.ResetColor();
        }
    
}