using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp22
{
    internal class LibraryItem
    {
        private string title;
        private string author;
        private int year;
        private bool isAvalible;

        public string Title { get; set; }
        public string Author { get; set; }
        public int Year
        {
            get { return year; }
            set
            {
                if (value > 0 && value < 2026)
                {
                    year = value;
                }
                else { year = 0; }
            }
        }
        public bool IsAvalible { get; set; }
        public LibraryItem(string title, string author, int year, bool isAvalible)
        {
            this.Title = title;
            this.Author = author;
            this.Year = year;
            this.IsAvalible = isAvalible;
        }
    }
}
