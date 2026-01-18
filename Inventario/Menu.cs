namespace Inventario;

public class LlamarMenu
{
    private GestorInventario _gestor;


    public LlamarMenu()
    {
        _gestor = new GestorInventario();
    }

    public void Usar()
    {
        int opcion;

        do
        {
            MostrarMenu();
            opcion = EntradaTeclado.LeerEntero("alige una opción: ");
            Menu(opcion);

        } while (opcion != 0);
        
        GuardarProductos();
        Console.WriteLine("saliendo....");
    }

    private void MostrarMenu()
    {
        Console.WriteLine("====== MENÚ INVENTARIO ======");
        Console.WriteLine("1. ver inventario");
        Console.WriteLine("2. buscar producto por ID");
        Console.WriteLine("3. agregar producto");
        Console.WriteLine("4. guardar inventario");
        Console.WriteLine("0. salir");
    }

    private void Menu(int opcion)
    {
        switch (opcion)
        {
            case 1:
                VerInventario();
                break;
            case 2:
                BuscarProducto();
                break;
            case 3:
                AgregarProducto();
                break;
            case 4:
                GuardarProductos();
                break;
            case 0:
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Error.WriteLine("opcion no valida.");
                Console.ResetColor();
                break;
        }
    }

    private void VerInventario()
    {
        foreach (var p in _gestor.ObtenerTodo())
        {
            Console.WriteLine(
                $"el nombre: [{p.Nombre}], precio: [{p.Precio}], stock: [{p.Stock}], estado: [{p.Estado}]");
        }
    }

    private void BuscarProducto()
    {
        int id = EntradaTeclado.LeerEntero("ponga el id:");
        Producto? p = _gestor.ObtenerProductoId(id);
        if (p == null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("no existe");
            Console.ResetColor();
            return;
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"encontrado, el nombre es: [{p.Nombre}]");
        Console.ResetColor();
    }

    private void AgregarProducto()
    {
        try
        {
            int id = EntradaTeclado.LeerEntero("ponga el id:");
            string? nombre = EntradaTeclado.LeerTexto("ponga el nombre:");
            decimal precio = EntradaTeclado.LeerPrecio("ponga el precio:");
            int stock = EntradaTeclado.LeerStock("ponga el stock del producto:");

            Producto p = new Producto(id, nombre, precio, stock, EstadoProducto.ACtivo);
            _gestor.AgregarProducto(p);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("agregado correctamente");
            Console.ResetColor();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void GuardarProductos()
    {
        _gestor.GuardarInventario();
    }

}