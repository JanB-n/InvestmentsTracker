using InvestmentsTracker.DbConnectors;
using InvestmentsTracker.Models;

namespace InvestmentsTracker.Repositories
{
    internal class PurchaseRepository : IPurchaseRepository
    {
        private readonly IDbConnector _dbConnector; 

        public PurchaseRepository(IDbConnector dbConnector) 
        {
            _dbConnector = dbConnector;
        }

        public IList<Purchase> GetAllPurchases()
        {
            var resources = _dbConnector.GetAllPurchases();

            IList<Purchase> purchases = [];

            foreach (var resource in resources)
            {
                Purchase purchase = CreatePurchase(resource);
                purchases.Add(purchase);
            }

            return purchases;
        }

        private Purchase CreatePurchase(Dictionary<string, object> resource)
        {
            string? month = resource["month"].ToString();
            int count = Convert.ToInt32(resource["count"]);
            double price = Convert.ToDouble(resource["price"]);

            return new Purchase(month, count, price);
        }
    }
}
