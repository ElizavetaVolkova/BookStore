using System;
namespace BookStore.Classes
{
    public class Book
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; } 
        public string Genre { get; set; } 
        public bool HasDiscount { get; set; }

        public Book(Guid id, string title, string author, string genre, bool hasDiscount)
        {
            Id = id;
            Title = title;
            Author = author;
            Genre = genre;
            HasDiscount = hasDiscount;
        }
    }
}