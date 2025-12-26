using LibrarySystem.Entity;
namespace LibrarySystem.Entity
{
    class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();

            Book book1 = new Book("OOP Basics", "Ali Rezaei", "1235846795487");
            Book book2 = new Book("Advanced C#", "Sara Ahmadi", "5489654231587");

            library.AddBook(book1);
            library.AddBook(book2);

           

            library.BorrowBook("OOP Basics");
            library.BorrowBook("Advanced C#");
            library.BorrowBook("Advanced C#");

            library.ReturnBook("Advanced C#");
            library.ReturnBook("OOP Basics");
            library.ReturnBook("OOP Basics");


        }
    }
}