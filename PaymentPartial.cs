using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP01
{
    public partial class Payment
    {
        
        public decimal TotalPrice => Price * Num;
    }
}
