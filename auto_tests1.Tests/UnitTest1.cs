using Xunit;
using Auto_test1;

namespace auto_tests1.Tests
{
    public class DiscountTests
    {
        [Fact]
        public void Discount_1000_return_900()
        {
            Discount_Calculator calculator= new Discount_Calculator();
            int result = calculator.discount10(1000);
            Assert.Equal(900, result);
        }

        [Fact]
        public void Discount_500_return_450()
        {
            Discount_Calculator calculator = new Discount_Calculator();
            int result = calculator.discount10(500);
            Assert.Equal(450, result);
        }

        [Fact]
        public void Discount_0_return_0()
        {
            Discount_Calculator calculator = new Discount_Calculator();
            int result = calculator.discount10(0);
            Assert.Equal(0, result);
        }

        [Fact]
        public void Discount_negativeprice_return_ThrowsException()
        {
            Discount_Calculator calculator = new Discount_Calculator();        
            Assert.Throws<ArgumentOutOfRangeException>(()=> calculator.discount10(-100));
        }

        [Fact]
        public void input_Discount_1000_return_900()
        {
            Discount_Calculator calculator = new Discount_Calculator();
            int result = calculator.discount10_Input("1000");
            Assert.Equal(900, result);
        }
        [Fact]
        public void input_Discount_negativeprice()
        {
            Discount_Calculator calculator = new Discount_Calculator();
            Assert.Throws<ArgumentOutOfRangeException>(() => calculator.discount10_Input("-1000"));
        }
        //[Fact]
        //public void input_Discount_letters()
        //{
        //    Discount_Calculator calculator = new Discount_Calculator();
        //    Assert.Throws<FormatException>(() => calculator.discount10_Input("letters"));
        //}
        [Theory]
        [InlineData("abc")]
        [InlineData("привет")]
        [InlineData("@#$%")]
        [InlineData("100abc")]
        public void input_Discount_notNumber(string input)
        {
            Discount_Calculator calculator = new Discount_Calculator();
            Assert.Throws<FormatException>(() => calculator.discount10_Input(input));
        }
    }
}
