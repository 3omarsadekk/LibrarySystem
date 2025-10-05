using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    internal class LibraryUser : User
    {
        public LibraryUser(string name)
        {
            Name = name;
        }
        public LibararyCard Card { get; set; }


        public void DisplayBooks(Library library)
        {
            library.DisplayBorrowedBooks();
        }

        public  void BorrwBook(int book,Library library) 
        {
            
            library.BorrwBook(book);
        }
  

}
}
