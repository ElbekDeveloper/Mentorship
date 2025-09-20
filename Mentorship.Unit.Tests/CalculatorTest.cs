namespace Mentorship.Unit.Tests
{
    public class CalculatorTest
    {
        [Theory]
        [InlineData(10, 20, 30)]
        [InlineData(5, 1, 6)]
        [InlineData(0, 7, 7)]
        public void ShouldAddTwoNumbers(
            double firstInput,
            double secondInput,
            double expectedResult)
        {
            // Arrange
            var calculator = new Calculator();

            // Act
            double actualResult =
                calculator.Add(firstInput, secondInput);

            // Assert
            Assert.Equal(expectedResult, actualResult);
        }

        [Fact]
        public void ShouldDivideTwoNumbers()
        {
            // Arrange
            double firstInput = 10;
            double secondInput = 5;
            double expectedResult = 2;
            var calculator = new Calculator();

            // Act
            double actualResult = 
                calculator.Divide(firstInput, secondInput);

            // Assert
            Assert.Equal(expectedResult, actualResult);
        }

        [Fact]
        public void ShouldThrowDivideByZeroExceptionOnDivideIfSecondNumberIsZero()
        {
            // Arrange
            double firstInput = 10;
            double invalidSecondInput = 0;

            string expectedExceptionMessage =
                "Denominator cannot be zero.";

            var calculator = new Calculator();

            // Act
            Action divideAction = () => 
                calculator.Divide(firstInput, invalidSecondInput);

            DivideByZeroException actualDivideByZeroException = 
                Assert.Throws<DivideByZeroException>(divideAction);

            // Assert
            Assert.Equal(expectedExceptionMessage, actualDivideByZeroException.Message);
        }
    }
}
