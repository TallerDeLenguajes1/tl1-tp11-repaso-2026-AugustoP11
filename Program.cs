using System.Text.Json;
using EspacioProducto;
using EspacioReporteProducto;
string path = @"E:\GitHub\Taller-de-lenguajes-1\tl1-tp11-repaso-2026-AugustoP11\productos1.json";
if (File.Exists(path))
{
    string jsonString = File.ReadAllText(path);
    List<Producto> listaProductos = JsonSerializer.Deserialize<List<Producto>>(jsonString);
    List<ReporteProducto> listaReporteProductos = new List<ReporteProducto>();
    foreach (Producto producto in listaProductos)
    {
        listaReporteProductos.Add(new ReporteProducto
        {
                Nombre = producto.Nombre,
                ValorTotalStock = producto.Precio * (double)producto.Stock,
                NecesitaRepo = producto.Stock < 3
        });
    }
    string jsonStringReporte = JsonSerializer.Serialize(listaReporteProductos);
    File.WriteAllText("Reporte.json", jsonStringReporte);
}