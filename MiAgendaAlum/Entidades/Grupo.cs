using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Grupo : IEquatable<Grupo>
    {
        public int IdGrupo { get; set; }
        public string NombreGrupo { get; set; }

        public Grupo() { }

        public Grupo(int idGrupo, string nombreGrupo) : this()
        {
            IdGrupo = idGrupo;
            NombreGrupo = nombreGrupo;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as Grupo);
        }

        public bool Equals(Grupo other)
        {
            return !(other is null) &&
                   IdGrupo == other.IdGrupo;
        }

        public override int GetHashCode()
        {
            return 1967458133 + IdGrupo.GetHashCode();
        }

        public override string ToString()
        {
            return NombreGrupo;
        }
    }
}
