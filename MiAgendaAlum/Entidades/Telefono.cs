using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Telefono : IEquatable<Telefono>
    {
        public int IdContacto { get; set; }
        public string Numero { get; set; }
        public string Descripcion { get; set; }

        public Telefono() { }
        public Telefono(int idContacto, string numero) : this()
        {
            IdContacto = idContacto;
            Numero = numero;
        }
        public Telefono(int idContacto, string numero, string descripcion) : this(idContacto, numero)
        {
            Descripcion = descripcion;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as Telefono);
        }

        public bool Equals(Telefono other)
        {
            return !(other is null) &&
                   IdContacto == other.IdContacto &&
                   Numero == other.Numero;
        }

        public override int GetHashCode()
        {
            int hashCode = -5148802;
            hashCode = hashCode * -1521134295 + IdContacto.GetHashCode();
            hashCode = hashCode * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Numero);
            return hashCode;
        }

        public override string ToString()
        {
            return Numero;
        }
    }
}
