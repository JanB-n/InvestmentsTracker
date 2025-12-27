namespace InvestmentsTracker.DbConnectors
{
    public interface IDbConnector
    {
        IList<Dictionary<string, object>> GetAllPurchases();
    }
}
