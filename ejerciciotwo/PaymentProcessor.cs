using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejerciciotwo
{
    public class PaymentProcessor
    {
        public void ExecutePayment(Order order, IPaymentMethod method)
        {
            if (order.IsPaid)
            {
                throw new InvalidOperationException($"Error: La orden {order.Id} ya fue pagada anteriormente.");
            }

            if (method.Process(order.AmountTotal))
            {
                order.MarkAsPaid(method.Name);
                Console.WriteLine($"Pago procesado con éxito para la orden {order.Id}");
            }
        }
    }
}
