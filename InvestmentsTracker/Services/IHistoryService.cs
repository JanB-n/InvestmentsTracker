using InvestmentsTracker.Models;

namespace InvestmentsTracker.Services
{
    public interface IHistoryService
    {
        IList<Purchase> GetAllPurchases();
    }
}
