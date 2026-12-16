using Xunit;
using Auto_test1;

namespace auto_tests1.Tests
{
    public class DiscountTests
    {
        [Fact]
        public void T1_Discount_1000_return_900()
        {
            Discount_Calculator calculator= new Discount_Calculator();
            int result = calculator.discount10(1000);
            Assert.Equal(900, result);
        }

        [Fact]
        public void T2_Discount_500_return_450()
        {
            Discount_Calculator calculator = new Discount_Calculator();
            int result = calculator.discount10(500);
            Assert.Equal(450, result);
        }

        [Fact]
        public void T3_Discount_0_return_0()
        {
            Discount_Calculator calculator = new Discount_Calculator();
            int result = calculator.discount10(0);
            Assert.Equal(0, result);
        }

        [Fact]
        public void T4_Discount_negativeprice_return_ThrowsException()
        {
            Discount_Calculator calculator = new Discount_Calculator();        
            Assert.Throws<ArgumentOutOfRangeException>(()=> calculator.discount10(-100));
        }


    }
}
