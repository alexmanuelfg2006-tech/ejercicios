using ejercicio_tienda;

Console.WriteLine("Tienda!");

Producto  Producto1 = new("Arroz",2.50m,10);
Producto  Producto2 = new("Frijoles",3.30m, 20);   
Producto  Producto3 = new("Aceite",5.75m, 6);

Console.WriteLine("Información de los productos en stock:");
Console.WriteLine($"Producto: {Producto1.Nombre}, Precio Unitario: {Producto1.PrecioUnitario}, Cantidad en Stock: {Producto1.CantidadEnStock}");    
Console.WriteLine($"Producto: {Producto2.Nombre}, Precio Unitario: {Producto2.PrecioUnitario}, Cantidad en Stock: {Producto2.CantidadEnStock}");
Console.WriteLine($"Producto: {Producto3.Nombre}, Precio Unitario: {Producto3.PrecioUnitario}, Cantidad en Stock: {Producto3.CantidadEnStock}"); 

Console.WriteLine($"Valor total en stock de {Producto1.Nombre}: {Producto1.CalcularValorTotalEnStock()}");
Console.WriteLine($"Valor total en stock de {Producto2.Nombre}: {Producto2.CalcularValorTotalEnStock()}");
Console.WriteLine($"Valor total en stock de {Producto3.Nombre}: {Producto3.CalcularValorTotalEnStock()}");

Console.WriteLine($"el valor total de todos los productos en el inventario es: {Producto1.CalcularValorTotalEnStock()+Producto2.CalcularValorTotalEnStock()+Producto3.CalcularValorTotalEnStock()}");


