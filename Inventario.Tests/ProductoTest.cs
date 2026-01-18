namespace Inventario.Tests;

public class ProductoTest
{

    [Fact]
    public void Producto_PrecioNegativo_DebeLanzarExcepcion()
    {
        Assert.Throws<ArgumentException>(() =>
            { 
                _ = new Producto(1, "prueba1", -23m, 5, EstadoProducto.Descatalogado);
            }
        );
    }
    
    
    [Fact]
    public void ComprobarProductos_MismoId_SonLoMismo()
    {
        
        //arrange
        var p1 = new Producto(1, "prueba1", 23m, 5, EstadoProducto.ACtivo);
        var p2 = new Producto(1, "prueba2", 1234m, 0, EstadoProducto.Descatalogado);
        
        //act 
        bool ok = p1.Equals(p2);
        
        
        //assert
        Assert.True(ok);
    }

    [Fact]
    public void CompararProductos_MismoId_MismoHascode()
    {
        var p1 = new Producto(1, "prueba1", 23m, 5, EstadoProducto.ACtivo);
        var p2 = new Producto(1, "prueba2", 1234m, 0, EstadoProducto.Descatalogado);
        
        Assert.Equal(p1.GetHashCode(), p2.GetHashCode());
    }
}