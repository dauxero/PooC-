using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejerciciotwo
{
    public class Order
    {
        public int Id { get; }
        public string Client { get; }
        public decimal AmountTotal { get; }
        public bool IsPaid { get; private set; } 
        public string MethodUsed { get; private set; } = "None";

        public Order(int id, string client, decimal amount)
        {
            Id = id;
            Client = client;
            AmountTotal = amount;
            IsPaid = false;
        }

        public void MarkAsPaid(string method)
        {
            IsPaid = true;
            MethodUsed = method;
        }

        public override string ToString()
        {
            string status = IsPaid ? $"Pagada con {MethodUsed}" : "Pendiente";
            return $"ID: {Id} | Cliente: {Client} | Monto: {AmountTotal:C} | Estado: {status}";
        }
    }
}
