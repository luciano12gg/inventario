 namespace Inventario;

class Program
{
    static void Main()
    {
        long memoriaInicial = GC.GetTotalMemory(true);
        LlamarMenu menu = new LlamarMenu();
        long memoriaFinal = GC.GetTotalMemory(true);
        
        long memoriaDiferencia = memoriaFinal - memoriaInicial;
        Console.WriteLine($"la memoria usada es : {memoriaDiferencia} bytes");
        
        menu.Usar();
        
    }
}





