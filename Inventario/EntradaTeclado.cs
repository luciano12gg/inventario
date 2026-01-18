
namespace Inventario;


public static class EntradaTeclado
{
    public static int LeerEntero(string mensaje)
    {
        int numero = 0;
        bool ok = false;
        while (!ok)
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();

            if (texto == "") Error("no puedes dejar esta opcion en blanco");
            else
            {

                ok = int.TryParse(texto, out numero);

                if (!ok) Error("lo introducido no es un numero");
            }
        }

        return numero;
    }

    public static decimal LeerPrecio(string mensaje)
    {
        decimal precio = 0;
        bool ok = false;

        while (!ok)
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();

            if (texto == "") Error("no puedes dejar esta opcion en blanco");

            else 
            {
                ok = decimal.TryParse(texto, out precio);

                if (!ok) Error("lo introducido no es un numero ");
                else if (precio <= 0)
                {
                    Error("El precio no puede ser menor a 0");
                    ok = false;
                }
            }
        }

        return precio;
    }

    public static int LeerStock(string mensaje)
    {
        int numero = 0;
        bool ok = false;

        while (!ok)
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();

            if (texto == "") Error("no puedes dejar esta opcion en blanco");

            else
            {
                ok = int.TryParse(texto, out numero);

                if (!ok) Error("no es un numero");
                else if (numero < 0)
                {
                    Error("el stock no puede ser negativo.");
                    ok = false;
                }
            }
        }

        return numero;
    }

    public static string? LeerTexto(string mensaje)
    {
        string? texto = "";

        while (texto == "")
        {
            Console.Write(mensaje);
            texto = Console.ReadLine();

            if (texto == "") Error("no puedes dejar esta opcion en blanco");
        }

        return texto;
    }


    public static void Error(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Error.WriteLine("X Error: " + mensaje);
        Console.ResetColor();
    }
    
    
}