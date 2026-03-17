using System;

namespace TuProyecto
{
    public class Vehiculo
    {
        // Propiedad 1: Marca del auto (Ej: Toyota, Tesla)
        public string Marca { get; set; }

        // Propiedad 2: Año de fabricación (Número entero)
        public int Anio { get; set; }

        // Propiedad 3: ¿Es un vehículo eléctrico? (Booleano)
        public bool EsElectrico { get; set; }

        // Método para mostrar el resumen del vehículo
        public void ImprimirFicha()
        {
            string tipo = EsElectrico ? "Ecológico (Eléctrico)" : "Combustión";
            Console.WriteLine($"Vehículo: {Marca} | Modelo: {Anio} | Tipo: {tipo}");
        }
    }
}