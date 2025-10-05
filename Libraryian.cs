using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    internal class Libraryian : User
    {
      
        public int EmployeeNumber { get; set; } 
        public Libraryian(string name)
        {
            Name = name; 
        }
        public void AddBook(Book book,Library lb)
        {
            lb.Add(book);
        }
        public void RemoveBook(string book,Library library)
        {
            library.Remove(book);
            Console.WriteLine("Book removed");
        }

    }
}
