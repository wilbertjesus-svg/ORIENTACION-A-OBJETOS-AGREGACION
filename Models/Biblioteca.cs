using System.Collections.Generic;
using System.Linq;

namespace BibliotecaApp.Models
{
    public class Biblioteca
    {
        private readonly List<Estanteria> _estanterias = new List<Estanteria>();
        public IReadOnlyList<Estanteria> Estanterias => _estanterias.AsReadOnly();

        public void AgregarEstanteria(Estanteria e) => _estanterias.Add(e);
        public bool EliminarEstanteria(Estanteria e) => _estanterias.Remove(e);
        public Estanteria BuscarEstanteriaPorId(string id) => _estanterias.FirstOrDefault(x => x.Id == id);
    }
}