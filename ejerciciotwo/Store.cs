using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejerciciotwo
{
    public class Store
    {
        private List<Order> orders = new List<Order>();
        private PaymentProcessor processor = new PaymentProcessor();

        public void AddOrders(Order order) => orders.Add(order);

        public Order ObtainOrder(int id) => orders.FirstOrDefault(o => o.Id == id);

        public void PayOrder(int id, IPaymentMethod method)
        {
            var order = ObtainOrder(id);
            if (order == null) return;

            try
            {
                processor.ExecutePayment(order, method);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void ShowSummary()
        {
            Console.WriteLine("\n Resumen de la tienda");
            decimal totaly = orders.Where(o => o.IsPaid).Sum(o => o.AmountTotal);
            int pending = orders.Count(o => !o.IsPaid);

            foreach (var o in orders) Console.WriteLine(o.ToString());

            Console.WriteLine($"Total Recaudado: {totaly:C}");
            Console.WriteLine($"Órdenes Pendientes: {pending}");
        }
    }
}
