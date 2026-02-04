using LibraryGUI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryGUI.data
{
    internal class Read
    {
        public List<Authors> Readauthors()
        {

            using (var context = new librarydbContext())
            {
                var users = context.Authors.ToList();
                return users;
            }
        }

        public List<Books> ReadBooks()
        {
            using (var context = new librarydbContext())
            {
                var books = context.Books.ToList();
                return books;
            }
        }

        public List<Categories> Readcategories()
        {
            using (var context = new librarydbContext())
            {
                var categories = context.Categories.ToList();
                return categories;

            }
        }
    }
}
