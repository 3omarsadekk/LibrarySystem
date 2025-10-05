namespace LibrarySystem
{
  internal   class Library
    {
        private List<Book> Books = new();
        private List<Book> BorrodBook = new();


        public void Display()
        {
            foreach(Book book in Books)
            {
                Console.WriteLine($"Title = {book.Title} Anthor = {book.Anthor} Year = {book.Year}");
            }

        }
        public void Add(Book book)
        {
            if (Books == null)
            {
                Console.WriteLine("library is nullpul");
            }
            else
            {
                Books.Add(book);
                Console.WriteLine("Book adedd succesflly");
            }

        }
        public void Remove(string book)
        {
            Book B1 = Books.FirstOrDefault(x => x.Title == book);
            Books.Remove(B1);

        }

        public void BorrwBook(int book)
        {
            
            var B1 = Books[book];
            if (B1 == null)
            {
                Console.WriteLine("library is nullpul");
            }
            else
            {
                Books.Remove(B1);             
                BorrodBook.Add(B1); 
                Console.WriteLine("Book borrowed successfully");
            }


        }
        public void DisplayBorrowedBooks()
        {
            
            if (BorrodBook == null || BorrodBook.Count == 0)
            {
                Console.WriteLine("No borrowed books.");
                return;
            }

            foreach (Book book in BorrodBook)
            {
                Console.WriteLine($"Title = {book.Title}, Author = {book.Anthor}, Year = {book.Year}");
            }
        }
        public void ard()
        {
            for (int i = 0; i > Books.Count; i++)
                Console.WriteLine($"{i + 1}Title{Books[i].Title} Anthor{Books[i].Anthor} Year{Books[i].Year}");
        }
    }
}

