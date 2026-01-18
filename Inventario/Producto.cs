namespace Inventario;

/// <summary>
/// representamos el producto del incventario
/// </summary>


public class Producto
{
    private decimal _precio;

    /// <summary>
    /// Identificador único del producto.
    /// </summary>
    public int Id { get; }

    /// <summary>
    /// Nombre del producto.
    /// </summary>
    public string? Nombre { get; private set; }

    /// <summary>
    /// Precio del producto y comprovamos que no pueda ser menor que 0.
    /// </summary>
    public decimal Precio
    {
        get { return _precio; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("El precio debe ser mayor que 0");

            _precio = value;
        }
    }

    /// <summary>
    /// Cantidad disponible del producto.
    /// </summary>
    public int Stock { get; private set; }

    /// <summary>
    /// Estado actual del producto.
    /// </summary>
    public EstadoProducto Estado { get; private set; }

    
   /// <summary>
   /// creamos el constructor del producto
   /// </summary>
   
    public Producto(int id, string? nombre, decimal precio, int stock, EstadoProducto estado)
    {
        Id = id;
        Nombre = nombre;
        Precio = precio;
        Stock = stock;
        Estado = estado;
    }

   
    /// <summary>
    /// comparamos dos productos por sus identificadores
    /// </summary>
    /// <param name="obj">es el objeto a comparar</param>
    /// <returns>devuelve true si los productos tienen el mismo id, y devuelve false si son distintos</returns>
    public override bool Equals(object? obj)
    {
        if (obj is Producto p) return this.Id == p.Id;
        return false;
    }

    /// <summary>
    /// devuelve el hash del producto basandose en su identificador
    /// </summary>
    public override int GetHashCode()
    {
        return Id;
    }
}