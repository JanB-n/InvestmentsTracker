using InvestmentsTracker.Models;
using InvestmentsTracker.Repositories;

namespace InvestmentsTracker.Services
{
    internal class HistoryService : IHistoryService
    {
        private readonly IPurchaseRepository _purchaseRepository;

        public HistoryService(IPurchaseRepository purchaseRepository)
        {
            _purchaseRepository = purchaseRepository;
        }

        public IList<Purchase> GetAllPurchases()
        {
            return _purchaseRepository.GetAllPurchases();
        }
    }
}
