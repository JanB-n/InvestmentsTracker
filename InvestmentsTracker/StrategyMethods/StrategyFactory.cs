namespace InvestmentsTracker.StrategyMethods
{
    internal class StrategyFactory
    {
        public static IStrategyMethod GetStrategy(StrategyType type)
        {
            return type switch
            {
                StrategyType.FIFO => new FIFO(),
                _ => throw new NotImplementedException()
            };
        }
    }
}
