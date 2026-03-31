using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicioone
{
    public interface IPrestable
    {
        bool StatusBorrowed { get; }
        string Userlocal { get; }
        void Lend(string usuario);
        void Returns();
    }
}
