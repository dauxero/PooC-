using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicioone
{
    public abstract class Material
    {
        public string Title { get; set; }
        public string Autor { get; set; }
        public int PublishYear { get; set; }

        public Material(string title, string autor, int publishyear)
        {
            Title = title;
            Autor = autor;
            PublishYear = publishyear;
        }

        public abstract string ObtainDescripcion();
    }
}
