using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp22
{
    internal class DVD : LibraryItem
    {
        private string duration;
        private double rating;

        public string Duration { get; set; }
        public double Rating
        {
            get { return rating; }
            set
            {
                if (value > 0 && value < 10) { rating = value; }
                else { rating = 0; }
            }
        }

        public DVD(string title, string author, int year, bool isAvalible, string duration, double rating) : base(title, author, year, isAvalible)
        {
            this.Duration = duration;
            this.Rating = rating;
        }
    }
}
