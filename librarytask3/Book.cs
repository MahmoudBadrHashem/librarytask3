

namespace librarytask3
{
    class Book
    {
        private string title;
        private string author;
        private string isbn;
        private bool availability;

        public Book(string title, string author, string isbn)
        {
            this.title = title;
            this.author = author;
            this.isbn = isbn;
            this.availability = true;
        }

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public string Author
        {
            get { return author; }
            set { author = value; }
        }

        public string ISBN
        {
            get { return isbn; }
            set { isbn = value; }
        }

        public bool Availability
        {
            get { return availability; }
            set { availability = value; }
        }
    }
}
