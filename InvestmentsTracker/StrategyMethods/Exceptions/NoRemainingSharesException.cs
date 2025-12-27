namespace InvestmentsTracker.StrategyMethods.Exceptions
{
    public class NoRemainingSharesException : InvalidOperationException
    {
        public NoRemainingSharesException()
            : base("Cannot calculate the cost basis per share of the remaining shares because the remaining shares count is 0.") { }
    }
}
