namespace Inventario;

public class GestorInventario
{
    
   
    private List<Producto> _inventario;


    /// <summary>
    /// inicializamos el inventario cargando los datos iniciales desde el almacenamiento
    /// </summary>
    public GestorInventario()
    {
        _inventario = GestorAlmacen.Cargar();
    }
    
    public void GuardarInventario()
    {
        GestorAlmacen.Guardar(_inventario);
    }
    
    /// <summary>
    /// guardamos el producto en el listado
    /// </summary>
    /// <param name="producto"></param>
    public void AgregarProducto(Producto producto)
    {
        _inventario.Add(producto);
    }

    
    /// <summary>
    /// recorremos la lista e imporimimos los productos que tengan el id introducido
    /// </summary>

    public Producto? ObtenerProductoId(int id)
    {
        foreach (var p in  _inventario)
        {
            if (p.Id == id) return p;
        }
        return null;
    }

    public List<Producto> ObtenerTodo()
    {
        return _inventario;
    }
    
}