using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp22
{
    internal class Book : LibraryItem
    {
        private int pages;
        private int iSBN;

        public int Pages
        {
            get { return pages; }
            set
            {
                if (value > 0)
                {
                    pages = value;
                }
                else
                {
                    pages = 0;
                }
            }
        }
        public int ISBN
        {
            get { return iSBN; }
            set
            {
                if (value > 0)
                {
                    iSBN = value;
                }
                else
                {
                    iSBN = 0;
                }
            }
        }

        public Book(string title, string author, int year, bool isAvalible, int pages, int iSBN) : base(title, author, year, isAvalible)
        {
            this.Pages = pages;
            this.ISBN = iSBN;
        }
    }
}
