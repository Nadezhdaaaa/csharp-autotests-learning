using System;
using System.Collections.Generic;
using System.Text;

namespace Auto_test1
{
    public class Discount_Calculator
    {
        public int discount10(int price)
        {
            if (price < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(price));
            }
            return price - price / 10;
        }
        
    }

}
