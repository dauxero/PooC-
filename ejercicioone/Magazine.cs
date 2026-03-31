using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicioone
{
    public class Magazine : Material
    {
        public int NumberEdition { get; set; }

        public Magazine(string title, string autor, int publishyear, int edit) : base(title, autor, publishyear)
        {
            NumberEdition = edit;
        }

        public override string ObtainDescripcion() => $"[Revista] {Title} - Edición #{NumberEdition}";
    }
}
