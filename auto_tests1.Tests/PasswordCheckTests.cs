using Auto_test1;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace auto_tests1.Tests
{
    public class PasswordCheckTests
    {
        [Theory]
        [InlineData("Abcdefg1")]
        [InlineData("Abcdefg1!@#")]
        [InlineData("Abcdefg1hijklmnopqrstuvwxyZ")]

        public void GoodPass_return_true(string input)
        {
            var pass_check = new PasswordSecure();
            bool result = pass_check.GoodPassword(input);
            Assert.True(result);
        }
        [Theory]
        [InlineData("Abcdef1")]
        [InlineData("abcdefg1")]
        [InlineData("ABCDEFG1")]
        [InlineData("Abcdefgh")]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("123456789")]
        [InlineData("Abcd efg1")]
        [InlineData("            ")]
        public void Pass_return_false(string input)
        {
            var pass_check = new PasswordSecure();
            bool result = pass_check.GoodPassword(input);
            Assert.False(result);
        }

    }
}
