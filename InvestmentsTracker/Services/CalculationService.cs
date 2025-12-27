using InvestmentsTracker.Models;
using InvestmentsTracker.Repositories;
using InvestmentsTracker.StrategyMethods;

namespace InvestmentsTracker.Services
{
    internal class CalculationService : ICalculationService
    {
        private readonly IPurchaseRepository _purchaseRepository;

        public CalculationService(IPurchaseRepository purchaseRepository) 
        {
            _purchaseRepository = purchaseRepository;
        }

        public CalculationResult Calculate(int sharesCount,  double sellingPrice, StrategyType type)
        {
            IList<Purchase> purchases = _purchaseRepository.GetAllPurchases();
            IStrategyMethod strategyMethod = StrategyFactory.GetStrategy(type);
            
            return strategyMethod.Calculate(sharesCount, sellingPrice, purchases);
        }
        
        
    }
}
