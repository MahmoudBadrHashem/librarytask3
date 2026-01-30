

namespace librarytask3
{
    class Library
    {
        private List<Book> books;

        public Library()
        {
            books = new List<Book>();
        }

        public void AddBook(Book book)
        {
            books.Add(book);
            Console.WriteLine($"Book '{book.Title}' added successfully.\n");
        }

        public void SearchBook(string keyword)
        {
            bool found = false;
            foreach (Book book in books)
            {
                if (book.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    book.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                {
                    found = true;
                    Console.WriteLine($"Title: {book.Title}, Author: {book.Author}, ISBN: {book.ISBN}, Available: {book.Availability}");
                }
            }
            if (!found)
            {
                Console.WriteLine("No books found with that keyword.");
            }
        }

        public void BorrowBook(string keyword)
        {
            foreach (Book book in books)
            {
                if (book.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                {
                    if (book.Availability)
                    {
                        book.Availability = false;
                        Console.WriteLine($"You have borrowed '{book.Title}'.");
                    }
                    else
                    {
                        Console.WriteLine($"The book '{book.Title}' is currently not available.");
                    }
                    return;
                }
            }
            Console.WriteLine($"Book with keyword '{keyword}' not found.");
        }

        public void ReturnBook(string keyword)
        {
            foreach (Book book in books)
            {
                if (book.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                {
                    book.Availability = true;
                    Console.WriteLine($"You have returned '{book.Title}'.");
                    return;
                }
            }
            Console.WriteLine($"Book with keyword '{keyword}' not found.");
        }
    }
}
