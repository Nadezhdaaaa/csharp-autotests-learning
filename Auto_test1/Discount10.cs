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
        public int discount10_Input(string input)
        {
            int price = int.Parse(input);
            return discount10(price);
        }

    }

}
