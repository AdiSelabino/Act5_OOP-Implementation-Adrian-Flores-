using System;

namespace Act5_OOP_Implementation____Adrian_Flores_
{
    internal class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Pages { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine("Book Title: " + Title);
            Console.WriteLine("Author: " + Author);
            Console.WriteLine("Pages: " + Pages);
        }

        public void Read()
        {
            Console.WriteLine($"Reading '{Title}' by {Author}...");
        }

        public void Bookmark()
        {
            Console.WriteLine($"Bookmarking a page in '{Title}'.");
        }
    }
}