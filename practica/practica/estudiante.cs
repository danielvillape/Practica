using System;

namespace practica
{
    public class Estudiante
    {
        // Propiedad 1: Nombre completo (Texto)
        public string Nombre { get; set; }

        // Propiedad 2: Edad (Número entero)
        public int Edad { get; set; }

        // Propiedad 3: ¿Está matriculado? (Booleano: true/false)
        public bool EstaMatriculado { get; set; }

        // Método para imprimir la ficha del alumno
        public void FichaResumen()
        {
            string estado = EstaMatriculado ? "Activo" : "Inactivo";
            Console.WriteLine($"Alumno: {Nombre} | Edad: {Edad} años | Estado: {estado}");
        }
    }
}
