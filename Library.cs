using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPTask3
{
    public class Library
    {
        public Dictionary<int, Book> books = new Dictionary<int, Book>();
        public Dictionary<int, Member> members = new Dictionary<int, Member>();

        public void AddBook(Book book)
        {
            if (books.ContainsKey(book.ISBN))
            {
                Console.WriteLine($"Book with isbn {book.ISBN} already exists.");
                return;
            }

            Console.WriteLine($"Book with isbn {book.ISBN} is added successfully.");
            books.Add(book.ISBN, book);
        }

        public void RegisterMember(Member member) {
            if (members.ContainsKey(member.MemberId))
            {
                Console.WriteLine($"Member with memberId {member.MemberId} already exists.");
                return;
            }

            Console.WriteLine($"Member with memberId {member.MemberId} is added successfully.");
            members.Add(member.MemberId, member);
        }

        public void ShowAllBooks()
        {
            int i = 1;
            Console.WriteLine("All Books in the library: ");
            foreach (var book in books) {
                Console.WriteLine($"Book {i}");
                book.Value.DisplayBookInfo();
                i++;
            }
        }

        public void ShowAvailableBooks() {
            int i = 1;
            Console.WriteLine("All Available Books in the library: ");
            foreach (var book in books)
            {
                if (book.Value.IsAvailable) { 
                    Console.WriteLine($"Book {i}");
                    book.Value.DisplayBookInfo();
                    i++;
                }
            }
        }
    }
}
