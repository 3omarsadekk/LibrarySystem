namespace LibrarySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.WriteLine("Welcom To the Libarary System");
            Library l3 = new Library();
            while (true)
            {
                Console.WriteLine("Are You librarian or Regular user(L/R)");
                var userType = Console.ReadLine().ToUpper()[0];
                if (userType == 'L')
                {
                    Console.WriteLine("welcom Libraryian, entar Your name");
                    var Libraryianname = Console.ReadLine();
                    Libraryian l1 = new Libraryian(Libraryianname);
                    Console.WriteLine($"Welcom {l1.Name}");
                    while (true)
                    {

                        Console.WriteLine("Please Show To add book(A)/ Remove(R)/Display book(D)/ Back (B)");
                        var Choce = Console.ReadLine().ToUpper()[0];
                        switch (Choce)
                        {
                            case 'A':
                                Console.WriteLine("Entar book details");
                                Console.WriteLine("book name");
                                string name = Console.ReadLine();
                                Console.WriteLine("book Author");
                                string bookAuthor = Console.ReadLine();
                                Console.WriteLine("Book year");
                                int bookyear = Convert.ToInt32(Console.ReadLine());
                                Book b1 = new Book()
                                {
                                    Title = name,
                                    Anthor = bookAuthor,
                                    Year = bookyear
                                };
                                l1.AddBook(b1, l3);

                                break;
                            case 'R':
                                Console.WriteLine("please entar name book to Remove");
                                var booktoRemove = Console.ReadLine();
                                l1.RemoveBook(booktoRemove, l3);
                                break;
                            case 'D':
                                Console.WriteLine("The book List");
                                l1.DisplayBooks(l3);
                                break;
                            case 'B': 
                                goto EndLibrarian;



                        }
                    }
                EndLibrarian:;
                }


                else if (userType == 'R')
                {
                    Console.WriteLine("welcom user, entar Your name");
                    var name = Console.ReadLine();
                    LibraryUser U1 = new LibraryUser(name);
                    Console.WriteLine($"Welcom {U1.Name}");
                    while (true)
                    {

                        Console.WriteLine("Please Show To Display book(D) or BorrwBook(B) / Back (C)");
                        var Choce = Console.ReadLine().ToUpper()[0];
                        switch (Choce)
                        {
                            case 'D':
                                Console.WriteLine("The book List");
                                U1.DisplayBooks(l3);
                                break;
                            case 'B':
                                l3.ard();
                                Console.WriteLine("book name");
                                string input = Console.ReadLine();
                                Book b1 = new Book(input);
                                int index;
                                int.TryParse(input, out index);
                                    U1.BorrwBook(index, l3);
                                    break;
                            case 'C':
                                        goto EndUser;
                                    }
                                }
                            EndUser:;

                        }
                else
                        {
                            Console.WriteLine("Please Entar Correct Value (L or R)");
                        }
                    }
                }
            }
        }








