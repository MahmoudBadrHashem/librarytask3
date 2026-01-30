
namespace librarytask3
{
    class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();

            while (true)
            {
                Console.WriteLine("\n--- Library Management System ---");
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. Search Book");
                Console.WriteLine("3. Borrow Book");
                Console.WriteLine("4. Return Book");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter Title: ");
                        string title = Console.ReadLine();
                        Console.Write("Enter Author: ");
                        string author = Console.ReadLine();
                        Console.Write("Enter ISBN: ");
                        string isbn = Console.ReadLine();
                        library.AddBook(new Book(title, author, isbn));
                        break;

                    case "2":
                        Console.Write("Enter keyword to search (Title or Author): ");
                        string searchKeyword = Console.ReadLine();
                        library.SearchBook(searchKeyword);
                        break;

                    case "3":
                        Console.Write("Enter keyword of book to borrow: ");
                        string borrowKeyword = Console.ReadLine();
                        library.BorrowBook(borrowKeyword);
                        break;

                    case "4":
                        Console.Write("Enter keyword of book to return: ");
                        string returnKeyword = Console.ReadLine();
                        library.ReturnBook(returnKeyword);
                        break;

                    case "5":
                        Console.WriteLine("Exiting the program...");
                        return;

                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }
    }
}
