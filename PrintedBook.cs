using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPTask3
{
    public class PrintedBook : Book
    {
        public PrintedBook(string title, string author, int iSBN, bool isAvailable) : base(title, author, iSBN, isAvailable) { }
        public override void DisplayBookInfo()
        {
            base.DisplayBookInfo();
            Console.WriteLine("This is a printed book.");
        }
    }
}
