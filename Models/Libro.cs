using System;

namespace BibliotecaApp.Models
{
    public class Libro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string ISBN { get; set; }

        public Libro() { }

        public Libro(string titulo, string autor, string isbn)
        {
            Titulo = titulo;
            Autor = autor;
            ISBN = isbn;
        }

        public override string ToString()
        {
            return $"{Titulo} — {Autor} (ISBN: {ISBN})";
        }
    }
}