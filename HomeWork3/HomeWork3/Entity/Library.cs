using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace LibrarySystem.Entity
{
    public class Library
    {
        public List<Book> Books { get; set; } = new List<Book>();



        public void AddBook(Book book)
        {
            Books.Add(book);
            Console.WriteLine($" Book '{book.Title}' added to library.");

        }

        public void BorrowBook(String title)
        {
            Book book = Books.Find(b => b.Title.Equals(title));
            if (book != null)
            {
                if (book.IsAvailable)
                {
                    book.IsAvailable = false;
                    Console.WriteLine($"You borrowed '{book.Title}'.");

                }
                else
                {
                    Console.WriteLine($"Sorry, '{book.Title}' is not available.");
                }

            }
            else
            {
                Console.WriteLine($"Book '{title}' not found in library.");

            }
        }
        public void ReturnBook(string title)
        {
            Book book = Books.Find(b => b.Title.Equals(title));
            if (book != null)
            {
                if (!book.IsAvailable)
                {
                    book.IsAvailable = true;
                    Console.WriteLine($"You returned '{book.Title}'.");

                }
                else
                {
                    Console.WriteLine($"Book '{book.Title}' was not borrowed.");

                }
            }
            else
            {
                Console.WriteLine($"Book '{title}' not found in library.");

            }

        }

    }
}
