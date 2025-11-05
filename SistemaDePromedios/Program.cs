using System;

namespace SistemaDePromedios
{
   
    public class Alumno
    {
        
        public string Nombre { get; set; }
        public double Cal1 { get; set; }
        public double Cal2 { get; set; }
        public double Cal3 { get; set; }
        public double Promedio { get; private set; }

    
        public void CalcularPromedio()
        {
            Promedio = (Cal1 + Cal2 + Cal3) / 3;
        }

    
        public void MostrarResultado()
        {
            string estado = Promedio >= 7 ? "Aprobado ✅" : "Reprobado ❌";
            Console.WriteLine($"\nAlumno: {Nombre}");
            Console.WriteLine($"Promedio: {Promedio:F2}");
            Console.WriteLine($"Estado: {estado}");
        }
    }


    public class SistemaPromedio
    {
        public void Ejecutar()
        {
            Alumno alumno = new Alumno();

            // Solicitar datos
            Console.Write("Ingresa el nombre del alumno: ");
            alumno.Nombre = Console.ReadLine();

            alumno.Cal1 = PedirCalificacion("Primera");
            alumno.Cal2 = PedirCalificacion("Segunda");
            alumno.Cal3 = PedirCalificacion("Tercera");

         
            alumno.CalcularPromedio();

        
            alumno.MostrarResultado();
        }

      
        private double PedirCalificacion(string numero)
        {
            double cal;
            Console.Write($"Ingresa la {numero} calificación: ");
            while (!double.TryParse(Console.ReadLine(), out cal) || cal < 0 || cal > 10)
            {
                Console.Write("⚠️ Ingresa una calificación válida (0-10): ");
            }
            return cal;
        }
    }

    // Clase Program con el punto de entrada
    class Program
    {
        static void Main(string[] args)
        {
            SistemaPromedio sistema = new SistemaPromedio();
            sistema.Ejecutar();

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
