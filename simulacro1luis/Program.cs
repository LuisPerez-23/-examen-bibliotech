namespace simulacro1luis
{
    internal class Program
    {
        public static void guardarLibro(List<Libro> lista, string ruta)
        {
            StreamWriter escritor = File.CreateText(ruta);
           

            foreach (Libro libro in lista)
            {
                escritor.WriteLine($"{libro.Titulo};{libro.Autor};{libro.Anyo};{libro.Disponible}");
            }
            escritor.Close();
        }


        static void main (string[] args)
        {
            List<Libro> biblioteca = new List<Libro>();
            biblioteca.Add(new Libro("Cien años de soledad", "Gabriel García Márquez", 1967));
            biblioteca.Add(new Libro("Don Quijote de la Mancha", "Miguel de Cervantes", 1605));
            biblioteca.Add(new Libro("La sombra del viento", "Carlos Ruiz Orwell", 2001));

            foreach (Libro libro in biblioteca)
            {
                Console.WriteLine(libro.ToString());
            }
            foreach (Libro libro in biblioteca)
            {
                if (libro.Autor.Contains("Orwell"))
                {
                    Console.WriteLine(libro.ToString());
                }
                }

            DateTime fechaActual= DateTime.Now;
            Console.WriteLine($"Fecha actual: {fechaActual.ToShortDateString()}");

            guardarLibro(biblioteca, "biblioteca.txt");



        }
    }
}