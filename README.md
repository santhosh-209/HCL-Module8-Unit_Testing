Module 8: Unit Testing

Use Case: Shopping Cart Discount Calculator

Question: You have a simple DiscountCalculator class used in an e-commerce app to calculate the final payable price after applying a percentage discount. Write Unit Tests using xUnit to verify that the calculation works accurately for valid inputs and throws an exception for invalid inputs.

Given Code to Test (DiscountCalculator.cs): using System; namespace ShoppingApp { public class DiscountCalculator { public decimal CalculateFinalPrice(decimal originalPrice, decimal discountPercentage) { if (originalPrice < 0) { throw new ArgumentException("Price cannot be negative."); } if (discountPercentage < 0 || discountPercentage > 100) { throw new ArgumentException("Discount must be between 0 and 100."); } decimal discountAmount = (originalPrice * discountPercentage) / 100; return originalPrice - discountAmount; } } }

Requirements: Create a test class DiscountCalculatorTests and write unit tests covering these four scenarios:

Standard Discount ([Fact]): Verify that a product costing 1000 with a 10% discount returns 900.
Zero Discount ([Fact]): Verify that a 0% discount returns the exact original price.
Invalid Discount Exception ([Fact]): Verify that passing a discount greater than 100 (e.g., 120%) throws an ArgumentException.
