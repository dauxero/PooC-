using ejerciciotwo;

class program
{
    static void Main()
    {
        Store myStore = new Store();

        
        myStore.AddOrders(new Order(1, "Hans", 150.00m));
        myStore.AddOrders(new Order(2, "Carlos", 200.00m));
        myStore.AddOrders(new Order(3, "Juanda", 50.00m));

       
        Console.WriteLine(" Procesando Pagos");
        myStore.PayOrder(1, new CardCredit());
        myStore.PayOrder(2, new BankTransfer());

        Console.WriteLine("\nIntento de doble pago");
        myStore.PayOrder(1, new CardCredit());

   
        myStore.ShowSummary();
    }
}
