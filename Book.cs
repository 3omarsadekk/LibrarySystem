using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    internal class Book
    {
        public string Title { get; set; }
        public string Anthor { get; set; }
        public  int Year { get; set; }

        public Book(string Title)
        {
            this.Title = Title;
        }
        public Book()
        {
            
        }
    }
    
}
