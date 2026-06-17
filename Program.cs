using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3_Ex
{
    class Program
    {
        static void Main(string[] args)
        {

            List<ProyectoMinero> proyectos = new List<ProyectoMinero>();

            int opcion = 0;

            while (opcion != 4)
            {
                Console.Clear();

                Console.WriteLine("===== SISTEMA DE PROYECTOS MINEROS =====");
                Console.WriteLine("1. Registrar proyecto");
                Console.WriteLine("2. Listar proyectos");
                Console.WriteLine("3. Mostrar inversión total");
                Console.WriteLine("4. Salir");
                Console.Write("Opción: ");

                opcion = Convert.ToInt32(Console.ReadLine());

                if (opcion == 1)
                {
                    Console.Write("Nombre del proyecto: ");
                    string nombre = Console.ReadLine();

                    Console.Write("Inversión (millones US$): ");
                    double inversion = Convert.ToDouble(Console.ReadLine());

                    proyectos.Add(new ProyectoMinero(nombre, inversion));

                    Console.WriteLine("Proyecto registrado.");
                    Console.ReadKey();
                }
                else if (opcion == 2)
                {
                    Console.WriteLine("\nLISTA DE PROYECTOS");

                    foreach (ProyectoMinero p in proyectos)
                    {
                        Console.WriteLine(p.Nombre + " - US$ " + p.Inversion + " millones");
                    }

                    Console.ReadKey();
                }
                else if (opcion == 3)
                {
                    double total = 0;

                    foreach (ProyectoMinero p in proyectos)
                    {
                        total += p.Inversion;
                    }

                    Console.WriteLine("Inversión total: US$ " + total + " millones");
                    Console.ReadKey();
                }
            }
        }
    }

    class ProyectoMinero
    {
        public string Nombre;
        public double Inversion;

        public ProyectoMinero(string nombre, double inversion)
        {
            Nombre = nombre;
            Inversion = inversion;
        }


    }
    
}
