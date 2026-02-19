using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp4
{
    internal class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public bool IsADiscount { get; set; }

        public Book ()
        {

        }
        public Book(int id, string title, string author, string genre, bool isaDiscount)
        {
            Id = id;
            Title = title;
            Author = author;
            Genre = genre;
            IsADiscount = isaDiscount;
        }
    }
}
