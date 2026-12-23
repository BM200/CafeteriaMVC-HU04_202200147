using CafeteriaMVC.Models;

namespace CafeteriaMVC.Data;

public static class ProductoRepository
{
    private static readonly List<Producto> _productos = new()
    {
        new Producto { Id = 1, Nombre = "Café Americano", Categoria = "Bebidas", Precio = 15.00m, Activo = true },
        new Producto { Id = 2, Nombre = "Sándwich de Pollo", Categoria = "Comida", Precio = 28.00m, Activo = true },
        new Producto { Id = 3, Nombre = "Muffin de Chocolate", Categoria = "Postres", Precio = 18.00m, Activo = false },
        new Producto { Id = 4, Nombre = "Jugo de Naranja Natural", Categoria = "Bebidas", Precio = 12.00m, Activo = true },
        new Producto { Id = 5, Nombre = "Ensalada César", Categoria = "Comida", Precio = 35.00m, Activo = false }
    };

    public static List<Producto> ObtenerTodos() => _productos;

    public static List<Producto> ObtenerActivos() => _productos.Where(p => p.Activo).ToList();

    public static void CambiarEstado(int id)
    {
        var producto = _productos.FirstOrDefault(p => p.Id == id);
        if (producto is not null)
        {
            producto.Activo = !producto.Activo;
        }
    }
}