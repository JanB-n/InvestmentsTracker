using InvestmentsTracker.Models;

namespace InvestmentsTracker.Repositories
{
    public interface IPurchaseRepository
    {
        IList<Purchase> GetAllPurchases();
    }
}
