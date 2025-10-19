using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    internal class Menu


    {

        private Library _library;

        public Menu(Library library)
        {
            _library = library;
        }
        


        Book AddBook()
        {
            Console.Write("Ange bokens titel: ");
            string title = Console.ReadLine();
            Console.Write("Ange författarens namn: ");
            string author = Console.ReadLine();
            Book newBook = new Book(title, author);
            _library.AddBook(newBook);
            return newBook;
        }
        Book ReturnBook()
        {
            Console.Write("Ange bokens titel: ");
            string title = Console.ReadLine();
            var book = _library.FindBook(title);
            if (book != null)
            {
                book.ReturnBook();
                Console.WriteLine($"Boken '{book.Title}' har lämnats tillbaka.");
            }
            else
            {
                Console.WriteLine("Boken hittades inte.");
            }
            return book;
        }
        // 📋 Huvudmenyn
        public void Show()
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("📚 Välkommen till Biblioteket!");
                Console.WriteLine("1. Visa tillgängliga böcker");
                Console.WriteLine("2. Låna bok");
                Console.WriteLine("3. Lämna tillbaka bok");
                Console.WriteLine("4. Lägg till ny bok");
                Console.WriteLine("5. Lägg till ny användare");
                Console.WriteLine("6. Avsluta");
                Console.Write("Välj ett alternativ: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        _library.ShowAvailableBooks();
                        break;
                    case "2":
                        BorrowBook();
                        break;
                    case "3":
                        ReturnBook();
                        break;
                    case "4":
                       AddBook();
                        break;
                    case "5":
                        Console.Write("Ange ditt namn: ");
                        string visitorName = Console.ReadLine();
                        Console.Write("Ange ditt födelseår: ");
                        int visitorBirthYear = int.Parse(Console.ReadLine());
                        Console.Write("Ange din stad: ");
                        string visitorCity = Console.ReadLine();
                        _library.AddVisitor(new Visitor(visitorName, visitorBirthYear, visitorCity));

                        break;
                    case "6":
                        running = false;

                        Console.WriteLine("Tack för att du använde bibliotekssystemet! Välkommen åter!");
                        break;
                    default:
                        Console.WriteLine("Ogiltigt val, försök igen.");
                        break;
                }

                Console.WriteLine("\nTryck på valfri tangent för att fortsätta...");
                Console.ReadKey();
            }
        }

        // 📖 Metod för att låna en bok
        private void BorrowBook()
        {
            Console.Write("Ange ditt namn: ");
            string visitorName = Console.ReadLine();
            var visitor = _library.FindVisitor(visitorName);
            if (visitor == null)
            {
                Console.WriteLine("Användaren finns inte.");
                return;
            }

            Console.Write("Ange bokens titel: ");
            string bookTitle = Console.ReadLine();
            var book = _library.FindBook(bookTitle);
            if (book == null)
            {
                Console.WriteLine("Boken hittades inte.");
            }
            else if (book.IsBorrowed)
            {
                Console.WriteLine("Boken är redan utlånad.");
            }
            else
            {
                visitor.BorrowBook(book);
                Console.WriteLine($"{visitor.Name} lånade '{book.Title}'.");
            }
        }
    }
}




