using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPTask3
{
    public abstract class Book
    {
        private static HashSet<int> usedISBNs = new HashSet<int>();
        public string Title { get; set; }
        public string Author { get; set; }
        public int ISBN { get; set; }
        public bool IsAvailable { get; set; }

        public Book(string title, string author, int iSBN, bool isAvailable)
        {
            if (!usedISBNs.Add(iSBN))
            {
                throw new Exception("ISBN already exists!");
            }
            Title = title;
            Author = author;
            ISBN = iSBN;
            IsAvailable = isAvailable;
        }

        public virtual void DisplayBookInfo()
        {
            Console.WriteLine($"Book Title: {Title}");
            Console.WriteLine($"Book Author: {Author}");
            Console.WriteLine($"Book ISBN: {ISBN}");
            Console.WriteLine($"Book Availability: {(IsAvailable ? "Available" : "Not Available")}");
        }

    }
}
