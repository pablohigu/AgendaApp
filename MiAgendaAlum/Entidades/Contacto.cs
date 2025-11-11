using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Contacto : IEquatable<Contacto>
    {
        public int IdContacto { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public Grupo Grupo { get; set; }
        public List<Telefono> Telefonos { get; set; }

        public Contacto()
        {
            Telefonos = new List<Telefono>();
        }
        public Contacto(int idContacto, string nombre, string email, Grupo grupo, List<Telefono> telefonos) : this()
        {
            IdContacto = idContacto;
            Nombre = nombre;
            Email = email;
            Grupo = grupo;
            Telefonos = telefonos;
        }
        public override bool Equals(object obj)
        {
            return Equals(obj as Contacto);
        }

        public bool Equals(Contacto other)
        {
            return !(other is null) &&
                   IdContacto == other.IdContacto;
        }

        public override int GetHashCode()
        {
            return 1603033169 + IdContacto.GetHashCode();
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}
