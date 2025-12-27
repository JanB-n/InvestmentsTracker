using InvestmentsTracker.Models;

namespace InvestmentsTracker.StrategyMethods.Validators
{
    internal class CalculateValidator
    {
        public bool validateSharesCount(int sharesCount, IList<Purchase> purchases)
        {
            int allShares = 0;

            foreach(var purchase in purchases)
            {
                allShares += purchase.Count;
            }

            if (sharesCount <= allShares)
                return true;

            return false;
        }
    }
}
