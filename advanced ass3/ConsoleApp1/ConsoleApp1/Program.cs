using System;
using System.Collections.Generic;

namespace Assignment03
{
    #region Book Class
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string[] Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }

        public Book(string isbn, string title, string[] authors, DateTime publicationDate, decimal price)
        {
            ISBN = isbn;
            Title = title;
            Authors = authors;
            PublicationDate = publicationDate;
            Price = price;
        }

        public override string ToString()
        {
            return $"{Title} - {ISBN}";
        }
    }
    #endregion

    #region BookFunctions Class
    public static class BookFunctions
    {
        public static string GetTitle(Book b)
        {
            return b.Title;
        }

        public static string GetAuthors(Book b)
        {
            return string.Join(", ", b.Authors);
        }

        public static string GetPrice(Book b)
        {
            return b.Price.ToString("C");
        }
    }
    #endregion

    #region LibraryEngine Class
    public class LibraryEngine
    {
        // a) User Defined Delegate
        public delegate string BookDelegate(Book b);

        public static void ProcessBooks(List<Book> books, BookDelegate fPtr)
        {
            foreach (var book in books)
            {
                Console.WriteLine(fPtr(book));
            }
        }

        // b) BCL Delegate (Func)
        public static void ProcessBooks(List<Book> books, Func<Book, string> fPtr)
        {
            foreach (var book in books)
            {
                Console.WriteLine(fPtr(book));
            }
        }
    }
    #endregion

    class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
            {
                new Book("111", "C# Basics", new string[] {"Ali", "Sara"}, new DateTime(2020,1,1), 200),
                new Book("222", "ASP.NET Core", new string[] {"Omar"}, new DateTime(2021,5,10), 350),
                new Book("333", "LINQ Guide", new string[] {"Mona","Hany"}, new DateTime(2019,3,15), 150)
            };

            Console.WriteLine("User Defined Delegate:");
            LibraryEngine.ProcessBooks(books, BookFunctions.GetTitle);

            Console.WriteLine("\nBCL Delegate (Func):");
            LibraryEngine.ProcessBooks(books, BookFunctions.GetAuthors);

            Console.WriteLine("\nAnonymous Method (GetISBN):");
            LibraryEngine.ProcessBooks(books, delegate (Book b)
            {
                return b.ISBN;
            });

            Console.WriteLine("\nLambda Expression (GetPublicationDate):");
            LibraryEngine.ProcessBooks(books, b => b.PublicationDate.ToShortDateString());
        }
    }
}
