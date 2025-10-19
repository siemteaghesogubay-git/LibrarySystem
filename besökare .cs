using LibrarySystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    public class Visitor
    {
        // 👤 Namn på användaren
        public string Name { get; set; }
        public int BirthYear { get; set; }
        public string City { get; set; }

        // 📚 Lista över böcker som användaren har lånat
        public List<Book> BorrowedBooks { get; private set; }

        // 🏗️ Konstruktor: skapar en ny besökare
        public Visitor(string name, int birthYear, string city)
        {
            Name = name;
            BirthYear = birthYear;
            City = city;
            BorrowedBooks = new List<Book>();
        }

            // 📖 Låna en bok
            public void BorrowBook(Book book)
            {
                if (!book.IsBorrowed)
                {
                    BorrowedBooks.Add(book);
                    book.Borrow();
                }
            }

            // 🔁 Lämna tillbaka en bok
            public void ReturnBook(Book book)
            {
                if (BorrowedBooks.Contains(book))
                {
                    BorrowedBooks.Remove(book);
                    book.ReturnBook();
                }
            }
        }

    }

