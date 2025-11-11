using CapaDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaPresentacionConsola
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Si te salen 5 líneas diciendo 'Debo escribir código para que funcione' es porque no has desarrollado el método DarDeAltaContacto o no lo has hecho bien");
            Console.ResetColor();

            // Crear una instancia de GestionAgenda
            GestionMiAgenda gestionAgenda = new GestionMiAgenda();
            string nombre, email;
            int idGrupo;
            List<Telefono> telefonos;
            // La primera vez que ejecute tras quitar errores añadirá 2 nuevos contactos
            // La primera vez que dr ejecute tras quitar errores añadirá 2 nuevos contactos

            nombre = "Aginaga Goyena Silvia";
            email = "";
            idGrupo = 99;
            // Con cualquiera de estas 2 posibilidades debe dar error por no pasar teléfonos (null o lista vacía)
            telefonos = null;
            // telefonos = new List<Telefono>();

            // Error por llamar al método DarDeAltaContacto con grupo incorrecto
            if (gestionAgenda.DarDeAltaContacto(nombre, email, idGrupo, telefonos, out string error))
            {
                Console.WriteLine($"Contacto '{nombre}' agregado con éxito.");
            }
            else
            {
                Console.WriteLine($"Error al agregar contacto '{nombre}': {error}");
            }
            idGrupo = 2;
            // Error por llamar al método DarDeAltaContacto sin telefonos
            if (gestionAgenda.DarDeAltaContacto(nombre, email, idGrupo, telefonos, out error))
            {
                Console.WriteLine($"Contacto '{nombre}' agregado con éxito.");
            }
            else
            {
                Console.WriteLine($"Error al agregar contacto '{nombre}': {error}");
            }

            // Ahora le pasamos una lista de teléfonos que también debe dar error por teléfono repetido
            telefonos = new List<Telefono> // Lista 
 {
     new Telefono { Numero = "646494949" },
     new Telefono { Numero = "948585858", Descripcion = "Casa" },
     new Telefono { Numero = "646494949", Descripcion = "Pareja" }
 };
            if (gestionAgenda.DarDeAltaContacto(nombre, email, idGrupo, telefonos, out error))
            {
                Console.WriteLine($"Contacto '{nombre}' agregado con éxito.");
            }
            else
            {
                Console.WriteLine($"Error al agregar contacto '{nombre}': {error}");
            }
            // Y con estos debería funcionar bien
            telefonos = new List<Telefono>
 {
     new Telefono { Numero = "646494949" },
     new Telefono { Numero = "948585858", Descripcion = "Casa" },
 };
            if (gestionAgenda.DarDeAltaContacto(nombre, email, idGrupo, telefonos, out error))
            {
                Console.WriteLine($"Contacto '{nombre}' agregado con éxito.");
            }
            else
            {
                Console.WriteLine($"Error al agregar contacto '{nombre}': {error}");
            }

            // Ahora añado otra persona válida
            nombre = "Martín Sarria David";
            email = "davidmartin@email.com";
            idGrupo = 2;
            telefonos = new List<Telefono>
 {
     new Telefono { Numero = "646494949" },
 };
            if (gestionAgenda.DarDeAltaContacto(nombre, email, idGrupo, telefonos, out error))
            {
                Console.WriteLine($"Contacto '{nombre}' agregado con éxito.");
            }
            else
            {
                Console.WriteLine($"Error al agregar contacto '{nombre}': {error}");
            }

            Console.Write("Pulsa una tecla para volver al formulario... ");
            Console.ReadKey();
        }
    }

}
