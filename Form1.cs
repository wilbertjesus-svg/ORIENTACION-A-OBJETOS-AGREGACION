using System;
using System.Windows.Forms;
using BibliotecaApp.Models;

namespace BibliotecaApp
{
    public partial class Form1 : Form
    {
        private Biblioteca _biblioteca = new Biblioteca();

        public Form1()
        {
            InitializeComponent();
            InicializarDatosDeEjemplo();
            RefrescarListas();
        }

        private void InicializarDatosDeEjemplo()
        {
            var e1 = new Estanteria("A1", "Planta baja");
            e1.AgregarLibro(new Libro("El Quijote","Miguel de Cervantes","978-84-376-0494-7"));
            e1.AgregarLibro(new Libro("Cien años de soledad","Gabriel García Márquez","978-84-376-0495-4"));

            var e2 = new Estanteria("B2", "Segundo piso");
            e2.AgregarLibro(new Libro("Fundamentos de Programación","Autor Ejemplo","978-0-000-00000-1"));

            _biblioteca.AgregarEstanteria(e1);
            _biblioteca.AgregarEstanteria(e2);
        }

        private void RefrescarListas()
        {
            lstEstanterias.Items.Clear();
            foreach (var est in _biblioteca.Estanterias)
                lstEstanterias.Items.Add(est);

            lstLibros.Items.Clear();
            if (lstEstanterias.SelectedItem is Estanteria sel)
            {
                foreach (var l in sel.Libros)
                    lstLibros.Items.Add(l);
            }
        }

        private void btnAgregarEstanteria_Click(object sender, EventArgs e)
        {
            var id = txtEstId.Text.Trim();
            var ubic = txtEstUbicacion.Text.Trim();
            if (string.IsNullOrEmpty(id)) { MessageBox.Show("Ingrese un Id para la estantería."); return; }
            var est = new Estanteria(id, ubic);
            _biblioteca.AgregarEstanteria(est);
            RefrescarListas();
        }

        private void btnEliminarEstanteria_Click(object sender, EventArgs e)
        {
            if (lstEstanterias.SelectedItem is Estanteria est)
            {
                _biblioteca.EliminarEstanteria(est);
                RefrescarListas();
            }
        }

        private void lstEstanterias_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstLibros.Items.Clear();
            if (lstEstanterias.SelectedItem is Estanteria est)
            {
                foreach (var l in est.Libros)
                    lstLibros.Items.Add(l);
            }
        }

        private void btnAgregarLibro_Click(object sender, EventArgs e)
        {
            if (lstEstanterias.SelectedItem is Estanteria est)
            {
                var titulo = txtLibroTitulo.Text.Trim();
                var autor = txtLibroAutor.Text.Trim();
                var isbn = txtLibroISBN.Text.Trim();
                if (string.IsNullOrEmpty(titulo)) { MessageBox.Show("Ingrese el título del libro."); return; }
                var libro = new Libro(titulo, autor, isbn);
                est.AgregarLibro(libro);
                lstLibros.Items.Add(libro);
            }
            else MessageBox.Show("Seleccione primero una estantería.");
        }

        private void btnEliminarLibro_Click(object sender, EventArgs e)
        {
            if (lstEstanterias.SelectedItem is Estanteria est && lstLibros.SelectedItem is Libro libro)
            {
                est.EliminarLibro(libro);
                lstLibros.Items.Remove(libro);
                RefrescarListas();
            }
        }

        private void lstEstanterias_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}