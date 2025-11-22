using System;
using System.Collections.Generic;
using System.Linq;

namespace BibliotecaApp
{
    public class Book
    {
        public string ISBN { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public bool Disponible { get; set; }

        public Book(string isbn, string titulo, string autor)
        {
            ISBN = isbn;
            Titulo = titulo;
            Autor = autor;
            Disponible = false;
        }
    }

    public class Loan
    {
        public string Usuario { get; set; }
        public string ISBN { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }

        public bool Activo => FechaDevolucion == null;

        public Loan(string usuario, string isbn)
        {
            Usuario = usuario;
            ISBN = isbn;
            FechaPrestamo = DateTime.Now;
        }
    }

    class Program
    {
        static List<Book> Libros = new List<Book>();
        static List<Loan> Prestamos = new List<Loan>();

        static void Main()
        {
            int opcion;

            do
            {
                Console.WriteLine("\n_____SISTEMA DE GESTIÓN DE BIBLIOTECA UCA_____");
                Console.WriteLine("1. Agregar libro");
                Console.WriteLine("2. Listar libros disponibles");
                Console.WriteLine("3. Buscar libro");
                Console.WriteLine("4. Prestar libro");
                Console.WriteLine("5. Devolver libro");
                Console.WriteLine("6. Listar préstamos activos");
                Console.WriteLine("7. Historial de préstamos por usuario");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1: AgregarLibro(); break;
                    case 2: ListarLibrosDisponibles(); break;
                    case 3: BuscarLibro(); break;
                    case 4: PrestarLibro(); break;
                    case 5: DevolverLibro(); break;
                    case 6: ListarPrestamosActivos(); break;
                    case 7: HistorialUsuario(); break;
                }

            } while (opcion != 0);
        }

        // -------------------- MÉTODOS --------------------

        static void AgregarLibro()
        {
            Console.Write("ISBN: ");
            string isbn = Console.ReadLine();

            Console.Write("Título: ");
            string titulo = Console.ReadLine();

            Console.Write("Autor: ");
            string autor = Console.ReadLine();

            Libros.Add(new Book(isbn, titulo, autor));
            Console.WriteLine("Libro agregado correctamente.");
        }

        static void ListarLibrosDisponibles()
        {
            var disponibles = Libros.Where(l => !l.Disponible).ToList();

            Console.WriteLine("\n_____LIBROS DISPONIBLES_____");

            if (!disponibles.Any())
            {
                Console.WriteLine("No hay libros disponibles.");
                return;
            }

            foreach (var libro in disponibles)
            {
                Console.WriteLine($"ISBN: {libro.ISBN} | {libro.Titulo} - {libro.Autor}");
            }
        }

        static void BuscarLibro()
        {
            Console.Write("Buscar por (título/autor/ISBN): ");
            string termino = Console.ReadLine().ToLower();

            var resultados = Libros.Where(l =>
                l.Titulo.ToLower().Contains(termino) ||
                l.Autor.ToLower().Contains(termino) ||
                l.ISBN.ToLower().Contains(termino)).ToList();

            Console.WriteLine("\n_____RESULTADOS DE BÚSQUEDA_____");

            if (!resultados.Any())
            {
                Console.WriteLine("No se encontraron coincidencias.");
                return;
            }

            foreach (var libro in resultados)
            {
                Console.WriteLine($"ISBN: {libro.ISBN} | {libro.Titulo} - {libro.Autor} | Prestado: {libro.Disponible}");
            }
        }

        static void PrestarLibro()
        {
            Console.Write("Ingrese ISBN del libro: ");
            string isbn = Console.ReadLine();

            var libro = Libros.FirstOrDefault(l => l.ISBN == isbn);

            if (libro == null)
            {
                Console.WriteLine("Libro no encontrado.");
                return;
            }

            if (libro.Disponible)
            {
                Console.WriteLine("El libro ya está prestado.");
                return;
            }

            Console.Write("Nombre del usuario: ");
            string usuario = Console.ReadLine();

            libro.Disponible = true;
            Prestamos.Add(new Loan(usuario, isbn));

            Console.WriteLine("Préstamo realizado.");
        }

        static void DevolverLibro()
        {
            Console.Write("Ingrese ISBN del libro a devolver: ");
            string isbn = Console.ReadLine();

            var libro = Libros.FirstOrDefault(l => l.ISBN == isbn);
            var prestamo = Prestamos.FirstOrDefault(p => p.ISBN == isbn && p.Activo);

            if (libro == null || prestamo == null)
            {
                Console.WriteLine("No existe un préstamo activo para ese libro.");
                return;
            }

            libro.Disponible = false;
            prestamo.FechaDevolucion = DateTime.Now;

            Console.WriteLine("El Libro fue devuelto correctamente.");
        }

        static void ListarPrestamosActivos()
        {
            var activos = Prestamos.Where(p => p.Activo).ToList();

            Console.WriteLine("\n_____PRÉSTAMOS ACTIVOS_____");

            if (!activos.Any())
            {
                Console.WriteLine("No hay préstamos activos.");
                return;
            }

            foreach (var p in activos)
            {
                Console.WriteLine($"Usuario: {p.Usuario} | ISBN: {p.ISBN} | Desde: {p.FechaPrestamo}");
            }
        }

        static void HistorialUsuario()
        {
            Console.Write("Digite el nombre del lector: ");
            string usuario = Console.ReadLine().ToLower();

            var historial = Prestamos.Where(p => p.Usuario.ToLower() == usuario).ToList();

            Console.WriteLine("\n=== HISTORIAL DE PRÉSTAMOS ===");

            if (!historial.Any())
            {
                Console.WriteLine("No hay registros para ese usuario.");
                return;
            }

            foreach (var p in historial)
            {
                string estado = p.Activo ? "Activo" : "Devuelto";
                Console.WriteLine($"ISBN: {p.ISBN} | Estado: {estado} | Fecha Préstamo: {p.FechaPrestamo} | Fecha Devolución: {p.FechaDevolucion}");
            }
        }
    }
}

