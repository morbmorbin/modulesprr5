using prr5.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prr5
{
    public class Helper
    {
        private static Furniture2Entities _context;

        public static Furniture2Entities GetContext()
        {
            if (_context == null)
            {
                _context = new Furniture2Entities();
            }
            return _context;
        }
    }
}
