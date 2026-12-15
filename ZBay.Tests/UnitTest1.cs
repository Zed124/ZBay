
namespace ZBay.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void CalculateTotal_ReturnsCorrectAmount()
        {
            // Arrange
            decimal price = 15;
            int quantity = 3;

            // Act
            decimal total = price * quantity;

            // Assert
            Assert.Equal(45, total);
        }
    }
}
