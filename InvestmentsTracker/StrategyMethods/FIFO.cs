using InvestmentsTracker.Models;
using InvestmentsTracker.StrategyMethods.Exceptions;
using InvestmentsTracker.StrategyMethods.Validators;

namespace InvestmentsTracker.StrategyMethods
{
    public class FIFO : IStrategyMethod
    {
        private CalculateValidator calculateValidator = new CalculateValidator();
        public CalculationResult Calculate(int sharesCount, double sellingPrice, IList<Purchase> purchases)
        {
            if (!calculateValidator.validateSharesCount(sharesCount, purchases))
                return new CalculationResult(0, Double.NaN, Double.NaN, Double.NaN);

            int remainingShares = CalculateRemainingShares(sharesCount, purchases);
            double totalProfit = CalculateTotalProfit(sharesCount, sellingPrice, purchases);
            double costBasisSoldShares;
            double costBasisRemainingShares;

            try
            {
                costBasisSoldShares = CalculateCostBasisSoldShares(sharesCount, purchases);
            }
            catch (NoSoldSharesException)
            {
                costBasisSoldShares = Double.NaN;
            }

            try
            {
                costBasisRemainingShares = CalculateCostBasisRemainingShares(sharesCount, remainingShares, purchases);
            }
            catch (NoRemainingSharesException)
            {
                costBasisRemainingShares = Double.NaN;
            }

            return new CalculationResult(remainingShares, costBasisSoldShares, costBasisRemainingShares, totalProfit);
        }

        private int CalculateRemainingShares(int sharesCount, IList<Purchase> purchases)
        {
            int allShares = 0;

            foreach (Purchase purchase in purchases)
            {
                allShares += purchase.Count;
            }

            return allShares - sharesCount;
        }

        private double CalculateCostBasisSoldShares(int sharesCount, IList<Purchase> purchases)
        {
            if (sharesCount == 0)
                throw new NoSoldSharesException();

            double sharesToSell = sharesCount;
            double fullCost = 0;

            foreach (var purchase in purchases)
            {
                if (sharesToSell >= purchase.Count)
                {
                    fullCost += purchase.Count * purchase.Price;
                    sharesToSell -= purchase.Count;
                }
                else
                {
                    fullCost += sharesToSell * purchase.Price;
                    sharesToSell -= sharesCount;
                    break;
                }
            }

            return fullCost / sharesCount;
        }

        private double CalculateCostBasisRemainingShares(int sharesCount, int remainingShares, IList<Purchase> purchases)
        {
            double sharesToSell = sharesCount;
            double fullCost = 0;

            foreach (var purchase in purchases)
            {
                if (sharesToSell >= purchase.Count)
                {
                    sharesToSell -= purchase.Count;
                }
                else
                {
                    if (sharesToSell > 0)
                    {
                        fullCost += (purchase.Count - sharesToSell) * purchase.Price;
                        sharesToSell = 0;
                    }
                    else
                    {
                        fullCost += purchase.Count * purchase.Price;
                    }
                }
            }

            if (remainingShares == 0)
                throw new NoRemainingSharesException();

            return fullCost / remainingShares;
        }

        private double CalculateTotalProfit(int sharesCount, double sellingPrice, IList<Purchase> purchases)
        {
            double sharesToSell = sharesCount;
            double profit = 0;

            foreach (var purchase in purchases)
            {
                if (sharesToSell >= purchase.Count)
                {
                    profit += purchase.Count * (sellingPrice - purchase.Price);
                    sharesToSell -= purchase.Count;
                }
                else
                {
                    profit += sharesToSell * (sellingPrice - purchase.Price);
                    sharesToSell -= sharesCount;
                    break;
                }
            }

            return profit;
        }

    }
}
