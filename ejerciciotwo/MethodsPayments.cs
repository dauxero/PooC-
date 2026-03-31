using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejerciciotwo
{
    public class CardCredit : IPaymentMethod
    {
        public string Name => "Tarjeta de Crédito";
        public bool Process(decimal amount)
        {
            Console.WriteLine($"Validando tarjeta... Cobrando {amount:C} exitosamente.");
            return true;
        }
    }

    public class BankTransfer : IPaymentMethod
    {
        public string Name => "Transferencia Bancaria";
        public bool Process(decimal amount)
        {
            Console.WriteLine($"Generando referencia bancaria para {amount:C}...");
            return true;
        }
    }
}
