using ejercicioone;

class program
{
    static void Main()
    {
        //instanciamos la clase
        Library mylibrary = new Library();

        //cargar datos
        mylibrary.Add(new Book("the witcher", "Andrzej Sapkowski", 1986, "4123"));
        mylibrary.Add(new Book("Refactoring", "Martin Fowler", 1999, "978-0201485677"));
        mylibrary.Add(new Magazine("Time", "Time USA LLC", 2023, 120));

        Console.WriteLine("Materiales disponibles:");
        //listamos los materiales disponibles
        mylibrary.AvailableList();


        //prestamo

        var book = mylibrary.Search("Refactoring");

        if (book is IPrestable prestable)
        {
            Console.WriteLine($"\n> Prestando '{book.Title}' a Carlos...");
            prestable.Lend("Carlos");

            // Intento fallido
            try
            {
                Console.WriteLine("> Intentando prestar de nuevo el mismo libro a Ana...");
                prestable.Lend("Ana");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AVISO: {ex.Message}");
            }

            Console.WriteLine("\n> Devolviendo el libro...");
            prestable.Returns();
        }

        Console.WriteLine("\nMateriales disponibles después del préstamo:");
        mylibrary.AvailableList();

    }
}
