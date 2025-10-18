using System;
using System.Collections.Generic;

namespace BibliotecaApp.Models
{
    public class Estanteria
    {
        public string Id { get; set; }
        public string Ubicacion { get; set; }
        private readonly List<Libro> _libros = new List<Libro>();
        public IReadOnlyList<Libro> Libros => _libros.AsReadOnly();

        public Estanteria() { }
        public Estanteria(string id, string ubicacion)
        {
            Id = id;
            Ubicacion = ubicacion;
        }

        public void AgregarLibro(Libro libro) => _libros.Add(libro);
        public bool EliminarLibro(Libro libro) => _libros.Remove(libro);
        public override string ToString() => $"Estantería {Id} — {Ubicacion} ({_libros.Count} libros)";
    }
}