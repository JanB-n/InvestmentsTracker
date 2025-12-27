namespace InvestmentsTracker.StrategyMethods.Exceptions
{
    public class NoSoldSharesException : InvalidOperationException
    {
        public NoSoldSharesException()
            : base("Cannot calculate the cost basis per share of the sold shares because the sold shares count is 0.") { }
    }
}
