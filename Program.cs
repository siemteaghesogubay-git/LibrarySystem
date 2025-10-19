namespace LibrarySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();

            // hårdkodad  några besökare i biblioteket
            Library library = new Library();
            library.AddVisitor(new Visitor("Alice", 1995, "Göteborg"));
            library.AddVisitor(new Visitor("Bob", 1992, "Los Angeles"));
            library.AddVisitor(new Visitor("Charlie", 1993, "Malmö"));
            library.AddVisitor(new Visitor("Diana", 1990, "Stockholm"));
            library.AddVisitor(new Visitor("Ethan", 1988, "Phoenix"));
            library.AddVisitor(new Visitor("Siem ", 1998, "Nyköping"));
            library.AddVisitor(new Visitor("Reza", 1985, "San Antonio"));
            library.AddVisitor(new Visitor("Aldor", 2000, "San Diego"));





            // hårdkodad några böcker i biblioteket
            library.AddBook(new Book("1984", "George Orwell")); 
            library.AddBook(new Book("To Kill a Mockingbird", "Harper Lee"));
            library.AddBook(new Book("The Great Gatsby", "F. Scott Fitzgerald"));
            library.AddBook(new Book("Pride and Prejudice", "Jane Austen"));
            library.AddBook(new Book("Moby Dick", "Herman Melville"));

            Menu menu = new Menu(library);

            // användarens huvudmenyn
            menu.Show();
        }


    }
}
