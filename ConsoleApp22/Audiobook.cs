using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp22
{
    internal class Audiobook : LibraryItem
    {
        private string duration;
        private string dictor;

        public string Duration { get; set; }
        public string Dictor { get; set; }

        public Audiobook(string title, string author, int year, bool isAvalible, string duration, string dictor) : base(title, author, year, isAvalible)
        {
            this.Duration = duration;
            this.Dictor = dictor;
        }
    }
}
