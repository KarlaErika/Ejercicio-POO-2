using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca_Sencilla
{
    internal class Libro
    {
        // Propiedades
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Paginas { get; set; }
        public bool Disponible { get; set; }

        public Libro(string titulo, string autor, int paginas)
        {
            Titulo = titulo;
            Autor = autor;
            Paginas = paginas;
            Disponible = true;
        }

        // Método Prestar
        public void Prestar()
        {
            if (Disponible)
            {
                Disponible = false;
                Console.WriteLine($"El libro '{Titulo}' a sido prestado");
            }
            else
            {
                Console.WriteLine($"El libro '{Titulo}' ya está prestado.");
            }
        }

        // Método Devolver
        public void Devolver()
        {
            if (!Disponible)
            {
                Disponible = true;
                Console.WriteLine($"El libro: '{Titulo}' ha sido devuelto");
            }
            else
            {
                Console.WriteLine($"El libro '{Titulo}' se encuentra disponible.");
            }
        }

        // Método MostrarInfo
        public void MostrarInfo(int indice)
        {
            string estado = Disponible ? "Disponible" : "Prestado";
            Console.WriteLine($"Título: {Titulo} | Autor: {Autor} | Páginas: {Paginas} | Estado: {estado}");
        }
    }
}
