using InvestmentsTracker.Models;
using InvestmentsTracker.StrategyMethods;

namespace InvestmentsTracker.Services
{
    public interface ICalculationService
    {
        CalculationResult Calculate(int sharesCount, double sellingPrice, StrategyType type);
    }
}
