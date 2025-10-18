namespace BibliotecaApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox lstEstanterias;
        private System.Windows.Forms.ListBox lstLibros;
        private System.Windows.Forms.TextBox txtEstId;
        private System.Windows.Forms.TextBox txtEstUbicacion;
        private System.Windows.Forms.Button btnAgregarEstanteria;
        private System.Windows.Forms.Button btnEliminarEstanteria;
        private System.Windows.Forms.TextBox txtLibroTitulo;
        private System.Windows.Forms.TextBox txtLibroAutor;
        private System.Windows.Forms.TextBox txtLibroISBN;
        private System.Windows.Forms.Button btnAgregarLibro;
        private System.Windows.Forms.Button btnEliminarLibro;

        private void InitializeComponent()
        {
            this.lstEstanterias = new System.Windows.Forms.ListBox();
            this.lstLibros = new System.Windows.Forms.ListBox();
            this.txtEstId = new System.Windows.Forms.TextBox();
            this.txtEstUbicacion = new System.Windows.Forms.TextBox();
            this.btnAgregarEstanteria = new System.Windows.Forms.Button();
            this.btnEliminarEstanteria = new System.Windows.Forms.Button();
            this.txtLibroTitulo = new System.Windows.Forms.TextBox();
            this.txtLibroAutor = new System.Windows.Forms.TextBox();
            this.txtLibroISBN = new System.Windows.Forms.TextBox();
            this.btnAgregarLibro = new System.Windows.Forms.Button();
            this.btnEliminarLibro = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lstEstanterias
            // 
            this.lstEstanterias.ItemHeight = 20;
            this.lstEstanterias.Location = new System.Drawing.Point(12, 12);
            this.lstEstanterias.Name = "lstEstanterias";
            this.lstEstanterias.Size = new System.Drawing.Size(300, 184);
            this.lstEstanterias.TabIndex = 0;
            this.lstEstanterias.SelectedIndexChanged += new System.EventHandler(this.lstEstanterias_SelectedIndexChanged_1);
            // 
            // lstLibros
            // 
            this.lstLibros.ItemHeight = 20;
            this.lstLibros.Location = new System.Drawing.Point(328, 12);
            this.lstLibros.Name = "lstLibros";
            this.lstLibros.Size = new System.Drawing.Size(420, 184);
            this.lstLibros.TabIndex = 1;
            // 
            // txtEstId
            // 
            this.txtEstId.Location = new System.Drawing.Point(12, 225);
            this.txtEstId.Name = "txtEstId";
            this.txtEstId.Size = new System.Drawing.Size(100, 26);
            this.txtEstId.TabIndex = 2;
            // 
            // txtEstUbicacion
            // 
            this.txtEstUbicacion.Location = new System.Drawing.Point(172, 225);
            this.txtEstUbicacion.Name = "txtEstUbicacion";
            this.txtEstUbicacion.Size = new System.Drawing.Size(100, 26);
            this.txtEstUbicacion.TabIndex = 3;
            // 
            // btnAgregarEstanteria
            // 
            this.btnAgregarEstanteria.Location = new System.Drawing.Point(12, 258);
            this.btnAgregarEstanteria.Name = "btnAgregarEstanteria";
            this.btnAgregarEstanteria.Size = new System.Drawing.Size(87, 40);
            this.btnAgregarEstanteria.TabIndex = 4;
            this.btnAgregarEstanteria.Text = "Agregar Estantería";
            this.btnAgregarEstanteria.Click += new System.EventHandler(this.btnAgregarEstanteria_Click);
            // 
            // btnEliminarEstanteria
            // 
            this.btnEliminarEstanteria.Location = new System.Drawing.Point(172, 258);
            this.btnEliminarEstanteria.Name = "btnEliminarEstanteria";
            this.btnEliminarEstanteria.Size = new System.Drawing.Size(89, 40);
            this.btnEliminarEstanteria.TabIndex = 5;
            this.btnEliminarEstanteria.Text = "Eliminar Estantería";
            this.btnEliminarEstanteria.Click += new System.EventHandler(this.btnEliminarEstanteria_Click);
            // 
            // txtLibroTitulo
            // 
            this.txtLibroTitulo.Location = new System.Drawing.Point(328, 225);
            this.txtLibroTitulo.Name = "txtLibroTitulo";
            this.txtLibroTitulo.Size = new System.Drawing.Size(100, 26);
            this.txtLibroTitulo.TabIndex = 6;
            // 
            // txtLibroAutor
            // 
            this.txtLibroAutor.Location = new System.Drawing.Point(558, 225);
            this.txtLibroAutor.Name = "txtLibroAutor";
            this.txtLibroAutor.Size = new System.Drawing.Size(100, 26);
            this.txtLibroAutor.TabIndex = 7;
            // 
            // txtLibroISBN
            // 
            this.txtLibroISBN.Location = new System.Drawing.Point(328, 258);
            this.txtLibroISBN.Name = "txtLibroISBN";
            this.txtLibroISBN.Size = new System.Drawing.Size(100, 26);
            this.txtLibroISBN.TabIndex = 8;
            // 
            // btnAgregarLibro
            // 
            this.btnAgregarLibro.Location = new System.Drawing.Point(558, 255);
            this.btnAgregarLibro.Name = "btnAgregarLibro";
            this.btnAgregarLibro.Size = new System.Drawing.Size(95, 43);
            this.btnAgregarLibro.TabIndex = 9;
            this.btnAgregarLibro.Text = "Agregar";
            this.btnAgregarLibro.Click += new System.EventHandler(this.btnAgregarLibro_Click);
            // 
            // btnEliminarLibro
            // 
            this.btnEliminarLibro.Location = new System.Drawing.Point(659, 255);
            this.btnEliminarLibro.Name = "btnEliminarLibro";
            this.btnEliminarLibro.Size = new System.Drawing.Size(89, 29);
            this.btnEliminarLibro.TabIndex = 10;
            this.btnEliminarLibro.Text = "Eliminar";
            this.btnEliminarLibro.Click += new System.EventHandler(this.btnEliminarLibro_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(760, 310);
            this.Controls.Add(this.lstEstanterias);
            this.Controls.Add(this.lstLibros);
            this.Controls.Add(this.txtEstId);
            this.Controls.Add(this.txtEstUbicacion);
            this.Controls.Add(this.btnAgregarEstanteria);
            this.Controls.Add(this.btnEliminarEstanteria);
            this.Controls.Add(this.txtLibroTitulo);
            this.Controls.Add(this.txtLibroAutor);
            this.Controls.Add(this.txtLibroISBN);
            this.Controls.Add(this.btnAgregarLibro);
            this.Controls.Add(this.btnEliminarLibro);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Form1";
            this.Text = "Sistema Biblioteca - Agregación";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}