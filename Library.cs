using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    internal class Library

    {

        // 📚 Lista över alla böcker i biblioteket
        public List<Book> Books { get; private set; }

        // 👥 Lista över alla besökare
        public List<Visitor> Visitors { get; private set; }

        // 🏗️ Konstruktor: skapar ett tomt bibliotek
        public Library()
        {
            Books = new List<Book>();
            Visitors = new List<Visitor>();
        }

        // ➕ Lägg till en ny bok
        public  void AddBook(Book book)
        {
            Books.Add(book);

            Console.WriteLine($"Boken '{book.Title}' har lagts till i biblioteket.");
        }

        // ➕ Lägg till en ny användare
        public  void AddVisitor(Visitor visitor)
        {
            Visitors.Add(visitor);
            Console.WriteLine($"Användaren '{visitor.Name}' har lagts till i biblioteket.");
        }

        // 👀 Visa alla böcker som inte är utlånade
        public void ShowAvailableBooks()
        {
            Console.WriteLine("Tillgängliga böcker:");
            foreach (var book in Books.Where(b => !b.IsBorrowed))
            {
                Console.WriteLine(book);
            }
        }

        // 🔎 Hitta en bok via titel
        public Book FindBook(string title)
        {
            return Books.FirstOrDefault(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        }

        // 🔎 Hitta en användare via namn
        public Visitor FindVisitor(string name)
        {
            return Visitors.FirstOrDefault(v => v.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }

}

