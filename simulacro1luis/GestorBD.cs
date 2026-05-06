using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace simulacro1luis
{
    internal class GestorBD
    {
        private MySqlConnection conexion;

        public GestorBD()
        {
            MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder();
            builder.Server = "localhost";
            builder.UserID = "root";
            builder.Password = "";
            builder.Database = "bibliotech";

            conexion = new MySqlConnection(builder.ConnectionString);
        }

        public void InsertarLibro(Libro libro)
        {
            try
            {
                conexion.Open();
                string query = "INSERT INTO libros (titulo, autor, anyo, disponible) VALUES (@titulo, @autor, @anyo, @disponible)";
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@titulo", libro.Titulo);
                cmd.Parameters.AddWithValue("@autor", libro.Autor);
                cmd.Parameters.AddWithValue("@anyo", libro.Anyo);
                cmd.Parameters.AddWithValue("@disponible", libro.Disponible);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al insertar el libro: " + ex.Message);
            }
            finally
            {
                conexion.Close();
            }
        }
        public List<Libro> ObtenerLibros()
        {
            List<Libro> libros = new List<Libro>();
            try
            {
                conexion.Open();
                string query = "SELECT titulo, autor, anyo, disponible FROM libros";
                MySqlCommand cmd = new MySqlCommand(query, conexion);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string titulo = reader.GetString("titulo");
                    string autor = reader.GetString("autor");
                    int anyo = reader.GetInt32("anyo");
                    bool disponible = reader.GetBoolean("disponible");
                    libros.Add(new Libro(titulo, autor, anyo) { Disponible = disponible });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al obtener los libros: " + ex.Message);
            }
            finally
            {
                conexion.Close();
            }
            return libros;
        }
    }
}
