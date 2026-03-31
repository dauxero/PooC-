using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicioone
{
    public class Book : Material, IPrestable
    {
        public string ISBN { get; set; }
        public bool StatusBorrowed { get; private set; } 
        public string Userlocal { get; private set; }

        public Book(string title, string autor, int publishyear, string isbn) : base(title, autor, publishyear)
        {
            ISBN = isbn;
        }

        public void Lend(string user)
        {
            if (StatusBorrowed) throw new Exception($"¡Error! '{Title}' ya lo tiene {Userlocal}.");
            StatusBorrowed = true;
            Userlocal = user;
        }

        public void Returns()
        {
            StatusBorrowed = false;
            Userlocal = null;
        }

        public override string ObtainDescripcion() => $"[book] {Title} ({PublishYear}) - ISBN: {ISBN}";
    }
}
