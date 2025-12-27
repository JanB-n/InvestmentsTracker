using InvestmentsTracker.Models;
using InvestmentsTracker.StrategyMethods;

namespace InvestmentsTrackerTests.FIFOTests
{
    [TestClass]
    public sealed class CalculateTotalProfitTests
    {
        [TestMethod]
        public void CalculateTotalProfitWhenCount100AnPrice25()
        {
            //Arrange
            IList<Purchase> purchases = getPurchases();
            int sharesCount = 100;
            double sellingPrice = 25;
            int expected = 500;
            IStrategyMethod fifo = new FIFO();

            //Act
            CalculationResult result = fifo.Calculate(sharesCount, sellingPrice, purchases);

            //Assert
            Assert.AreEqual(expected, result.TotalProfit, 0.0000001);
        }
        [TestMethod]
        public void CalculateTotalProfitWhenCount200AnPrice20()
        {
            //Arrange
            IList<Purchase> purchases = getPurchases();
            int sharesCount = 200;
            double sellingPrice = 20;
            int expected = -1000;
            IStrategyMethod fifo = new FIFO();

            //Act
            CalculationResult result = fifo.Calculate(sharesCount, sellingPrice, purchases);

            //Assert
            Assert.AreEqual(expected, result.TotalProfit, 0.0000001);
        }

        [TestMethod]
        public void CalculateTotalProfitForAllWhenPrice30()
        {
            //Arrange
            IList<Purchase> purchases = getPurchases();
            int sharesCount = 370;
            double sellingPrice = 30;
            int expected = 3400;
            IStrategyMethod fifo = new FIFO();

            //Act
            CalculationResult result = fifo.Calculate(sharesCount, sellingPrice, purchases);

            //Assert
            Assert.AreEqual(expected, result.TotalProfit);
        }

        [TestMethod]
        public void CalculateTotalProfitFor0()
        {
            //Arrange
            IList<Purchase> purchases = getPurchases();
            int sharesCount = 0;
            double sellingPrice = 10;
            int expected = 0;
            IStrategyMethod fifo = new FIFO();

            //Act
            CalculationResult result = fifo.Calculate(sharesCount, sellingPrice, purchases);

            //Assert
            Assert.AreEqual(expected, result.TotalProfit);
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
