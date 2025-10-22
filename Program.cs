using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca_Sencilla
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Libro> biblioteca = new List<Libro>
            {
                new Libro("Cien años de soledad", "Gabriel García Márquez", 471),
                new Libro("Don Quijote de la Mancha", "Miguel de Cervantes", 863),
                new Libro("El Principito", "Antoine de Saint-Exupéry", 96)
            };

            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("Bienvenido a la Biblioteca \n");
                Console.WriteLine("Lista de libros:");

                for (int i = 0; i < biblioteca.Count; i++)
                {
                    biblioteca[i].MostrarInfo(i + 1);
                }

                Console.WriteLine("\nSeleccione una opción:");
                Console.WriteLine("1. Prestar un libro");
                Console.WriteLine("2. Devolver un libro");
                Console.WriteLine("3. Salir");
                Console.Write("\nOpción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("\nIngrese el número del libro que desea prestar: ");
                        if (int.TryParse(Console.ReadLine(), out int indicePrestar) &&
                            indicePrestar > 0 && indicePrestar <= biblioteca.Count)
                        {
                            biblioteca[indicePrestar - 1].Prestar();
                        }
                        else
                        {
                            Console.WriteLine("La opción no es válida.");
                        }
                        break;

                    case "2":
                        Console.Write("\nIngrese el número del libro que desea devolver: ");
                        if (int.TryParse(Console.ReadLine(), out int indiceDevolver) &&
                            indiceDevolver > 0 && indiceDevolver <= biblioteca.Count)
                        {
                            biblioteca[indiceDevolver - 1].Devolver();
                        }
                        else
                        {
                            Console.WriteLine("La opción no es válida.");
                        }
                        break;

                    case "3":
                        salir = true;
                        Console.WriteLine("¡Gracias por usar la biblioteca!");
                        break;

                    default:
                        Console.WriteLine("La opción no es válida.");
                        break;
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresionar cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }
    }
}
