using InvestmentsTracker.Models;
using InvestmentsTracker.StrategyMethods;
using InvestmentsTracker.StrategyMethods.Exceptions;

namespace InvestmentsTrackerTests.FIFOTests
{
    [TestClass]
    public sealed class CalculateCostBasisRemainingSharesTests
    {
        [TestMethod]
        public void CalculateWhenRemainingSharesIs0()
        {
            //Arrange
            IList<Purchase> purchases = getPurchases();
            int sharesCount = 370;
            double sellingPrice = 10;
            double expected = Double.NaN;
            IStrategyMethod fifo = new FIFO();

            //Act
            CalculationResult result = fifo.Calculate(sharesCount, sellingPrice, purchases);

            //Assert
            Assert.AreEqual(expected, result.CostBasisRemainingShares);
        }


        [TestMethod]
        public void CalculateWhenRemainingSharesIsFull()
        {
            //Arrange
            IList<Purchase> purchases = getPurchases();
            int sharesCount = 0;
            double sellingPrice = 10;
            double expected = 20.81;
            IStrategyMethod fifo = new FIFO();

            //Act
            CalculationResult result = fifo.Calculate(sharesCount, sellingPrice, purchases);

            //Assert
            Assert.AreEqual(expected, result.CostBasisRemainingShares, 0.001);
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