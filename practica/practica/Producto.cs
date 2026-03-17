using System;

namespace TuProyecto
{
    public class Producto
    {
        // Propiedad 1: Nombre del producto
        public string Descripcion { get; set; }

        // Propiedad 2: Precio (Usamos decimal para mayor precisión monetaria)
        public decimal Precio { get; set; }

        // Propiedad 3: Fecha en que ingresó al inventario
        public DateTime FechaIngreso { get; set; }

        // Método para mostrar el precio con formato de moneda
        public void VerInfoProducto()
        {
            Console.WriteLine($"Producto: {Descripcion}");
            Console.WriteLine($"Precio: {Precio:C}"); // El :C le pone el símbolo de moneda
            Console.WriteLine($"Ingreso: {FechaIngreso.ToShortDateString()}");
        }
    } // Agregue producto 
}
