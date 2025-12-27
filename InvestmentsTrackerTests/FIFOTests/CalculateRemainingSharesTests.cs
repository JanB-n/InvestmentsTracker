using InvestmentsTracker.Models;
using InvestmentsTracker.StrategyMethods;

namespace InvestmentsTrackerTests.FIFOTests
{
    [TestClass]
    public sealed class CalculateRemainingSharesTests
    {
        [TestMethod]
        public void CalculateWhenRemainingSharesIs0()
        {
            //Arrange
            IList<Purchase> purchases = getPurchases();
            int sharesCount = 370;
            double sellingPrice = 10;
            int expected = 0;
            IStrategyMethod fifo = new FIFO();

            //Act
            CalculationResult result = fifo.Calculate(sharesCount, sellingPrice, purchases);

            //Assert
            Assert.AreEqual(expected, result.RemainingShares);
        }

        [TestMethod]
        public void CalculateWhenRemainingSharesIsAll()
        {
            //Arrange
            IList<Purchase> purchases = getPurchases();
            int sharesCount = 0;
            double sellingPrice = 10;
            int expected = 370;
            IStrategyMethod fifo = new FIFO();

            //Act
            CalculationResult result = fifo.Calculate(sharesCount, sellingPrice, purchases);

            //Assert
            Assert.AreEqual(expected, result.RemainingShares);
        }

        [TestMethod]
        public void CalculateWhenRemainingSharesIs100()
        {
            //Arrange
            IList<Purchase> purchases = getPurchases();
            int sharesCount = 270;
            double sellingPrice = 10;
            int expected = 100;
            IStrategyMethod fifo = new FIFO();

            //Act
            CalculationResult result = fifo.Calculate(sharesCount, sellingPrice, purchases);

            //Assert
            Assert.AreEqual(expected, result.RemainingShares);
        }

        private IList<Purchase> getPurchases()
        {
            IList<Purchase> purchases = [];

            purchases.Add(new Purchase("January", 100, 20));
            purchases.Add(new Purchase("February", 150, 30));
            purchases.Add(new Purchase("March", 120, 10));

            return purchases;
        }
    }
}
