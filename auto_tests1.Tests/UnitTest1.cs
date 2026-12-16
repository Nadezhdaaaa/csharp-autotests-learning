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


    }
}
