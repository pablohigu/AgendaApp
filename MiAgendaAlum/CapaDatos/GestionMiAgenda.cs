using Entidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class GestionMiAgenda
    {
        private string cadConexion;

        public GestionMiAgenda()
        {
            // Igual tienes que cambiar {Servidor.ServidorActual()} por tu nombre
            cadConexion = $"Data Source = {"."}; Initial Catalog = MiAgenda; Integrated Security = SSPI; MultipleActiveResultSets=true";
        }

        public bool DarDeAltaContacto(string nombre, string email, int idGrupo, List<Telefono> telefonos, out string error)
        {
            // Código que permita dar de alta un contacto, controlando que no
            error = "Debo escribir código para que funcione";
            return false;
        }
    }

}
