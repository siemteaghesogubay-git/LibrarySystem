using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{


    

    

        // 🔹 Klassen Book representerar en enskild bok i biblioteket.
        public class Book
        {
            // 📘 Titel på boken
            public string Title { get; set; }

            // ✍️ Författaren till boken
            public string Author { get; set; }

            // 🔒 Visar om boken är utlånad eller inte
            public bool IsBorrowed { get; private set; }

            // 🏗️ Konstruktor: körs när man skapar en ny bok
            public Book(string title, string author)
            {
                Title = title;
                Author = author;
                IsBorrowed = false; // Boken är tillgänglig som standard
            }

            // 📚 Låna boken
            public void Borrow()
            {
                IsBorrowed = true;
            }

            // 🔁 Lämna tillbaka boken
            public void ReturnBook()
            {
                IsBorrowed = false;
            }

            //     Visar bokinformation som text för ett enkelt utskriftsformat 
            public override string ToString()
            {
                return $"{Title} av {Author}" + (IsBorrowed ? " (Utlånad)" : "");
            }
        }




    

    }

