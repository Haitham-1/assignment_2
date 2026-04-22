using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_2
{
    internal class Customer
    {
        public string Name { get; set; }
        public string Country { get; set; }
        public List<Order> Orders { get; set; }
    }
}
