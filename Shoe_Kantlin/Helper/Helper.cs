using Shoe_Kantlin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoe_Kantlin.Helper
{
    internal class Helper
    {
        public static Shoe_StoreEntities _context;

        public static Shoe_StoreEntities GetContext()
        {
            if (_context == null)
                _context = new Shoe_StoreEntities();
            return _context;
        }
    }
}
