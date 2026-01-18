namespace Inventario.Tests;

public class InventarioTest
{
    [Fact]
    public void ObtenerProducto_idExiste_TieneQueDarProducto()
    {
        //arrange
        var gestor = new GestorInventario();

        //act
        var p = gestor.ObtenerProductoId(1);
        
        //assert
        Assert.NotNull(p);
        Assert.Equal(1, p.Id);
    }
    
    [Fact]
    public void ObtenerProducto_IdNoExiste_TieneQueDarNull()
    {
        //arrage
        var gestor = new GestorInventario();
        
        //act
        var p = gestor.ObtenerProductoId(0);

        //assert
        Assert.Null(p);
    }
}