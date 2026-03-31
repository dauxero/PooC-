using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejerciciotwo
{
    public interface IPaymentMethod
    {
        string Name { get; }
        bool Process(decimal amount);
    }
}
