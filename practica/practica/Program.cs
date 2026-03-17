using System;

namespace practica
{
    public class Videojuego
    {
        // Propiedad 1: El nombre del juego
        public string Titulo { get; set; }

        // Propiedad 2: El género (RPG, Shooter, Aventuras, etc.)
        public string Genero { get; set; }

        // Propiedad 3: La calificación que le das (0 a 10)
        public double Calificacion { get; set; }

        // Un método opcional para mostrar la info
        public void MostrarDetalles()
        {
            Console.WriteLine($"Juego: {Titulo} | Género: {Genero} | Nota: {Calificacion}");
        }
    }
}