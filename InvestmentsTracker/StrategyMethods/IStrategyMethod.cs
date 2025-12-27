using InvestmentsTracker.Models;

namespace InvestmentsTracker.StrategyMethods
{
    public interface IStrategyMethod
    {
        CalculationResult Calculate(int sharesCount, double sellingPrice, IList<Purchase> purchases);
    }

    public enum StrategyType
    {
        FIFO
    }
}
