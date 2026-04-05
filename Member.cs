using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPTask3
{
    public class Member
    {
        public string Name { get; set; }
        public int MemberId { get; set; }
        private Dictionary<int, Book> borrowedBooks = new Dictionary<int, Book>();
        private const int MAX_BOOKS = 3;

        public void BorrowBook(Book book)
        {
            if (borrowedBooks.Count >= MAX_BOOKS) {
                Console.WriteLine($"Can't borrow more than {MAX_BOOKS} books.");
                return;
            }

            if (borrowedBooks.ContainsKey(book.ISBN))
            {
                Console.WriteLine("You already borrowed this book.");
                return;
            }

            if (!book.IsAvailable)
            {
                Console.WriteLine($"Can't borrow book with ISBN {book.ISBN} as it is not available.");
                return;
            }

            borrowedBooks.Add(book.ISBN, book);
            book.IsAvailable = false;
            Console.WriteLine($"You borrowed book with isbn {book.ISBN}.");
        }

        public void ReturnBook(Book book)
        {
            if (borrowedBooks.ContainsKey(book.ISBN))
            {
                borrowedBooks.Remove(book.ISBN);
                book.IsAvailable = true;
                Console.WriteLine($"Book with ISBN {book.ISBN} is returned.");
            }
            else
            {
                Console.WriteLine($"Can't found book with isbn {book.ISBN}.");
            }
        }

    }
}
