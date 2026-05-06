using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace simulacro1luis
{
    public class Libro
    {
        private string titulo;
        private string autor;
        private int anyo;
        private bool disponible;


        public Libro(string titulo, string autor, int anyo)
        {
            this.titulo = titulo;
            this.autor = autor;
            this.anyo = anyo;
            this.disponible = true;
        }

        public string Titulo
        {
            get { return titulo; }
            set { titulo = value; }
        }
        public string Autor
        {
            get { return autor; }
            set { autor = value; }
        }
        public int Anyo
        {
            get { return anyo; }
            set { anyo = value; }
        }
        public bool Disponible
        {
            get { return disponible; }
            set { disponible = value; }
        }

        public override string ToString()
        {
            return $" {titulo}-{autor} ({anyo})";
        }

    }
}
