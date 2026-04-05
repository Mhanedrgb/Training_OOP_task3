namespace OOPTask3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();
            Book book1 = new EBook("Fight", "Mohaned", 2412354, true);
            Book book2 = new PrintedBook("Light", "Khaled", 22342134, true);
            Book book3 = new PrintedBook("Sight", "Ali", 2443534, true);


            library.AddBook(book1);
            library.AddBook(book2);
            library.AddBook(book3);

            Member member1 = new Member
            {
                Name = "Mohamed",
                MemberId = 1
            };

            library.RegisterMember(member1);
            member1.BorrowBook(book3);
            member1.BorrowBook(book2);

            member1.ReturnBook(book3);

            library.ShowAllBooks();
            library.ShowAvailableBooks();
        }
    }
}
