using System;
using System.Collections.Generic;
using System.Text;

namespace DiscountCalculator.Tests
{
    public class DiscountCalculatorTests
    {
        [Fact]
        public void CalculateFinalPrice_StandardDiscount()
        {
            DiscountCalculator calculator = new DiscountCalculator();
            decimal result = calculator.CalculateFinalPrice(1000, 10);
            Assert.Equal(900, result);
        }
        [Fact]
        public void CalculateFinalPrice_ZeroDiscount()
        {
            DiscountCalculator calculator = new DiscountCalculator();
            decimal result = calculator.CalculateFinalPrice(1000, 0);
            Assert.Equal(1000, result);
        }
        [Fact]
        public void CalculateFinalPrice_InvalidDiscount()
        {
            DiscountCalculator calculator = new DiscountCalculator();
            Assert.Throws<ArgumentException>(() => calculator.CalculateFinalPrice(1000, 120));
        }
    }
}