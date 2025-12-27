using InvestmentsTracker.Databases;

namespace InvestmentsTracker.DbConnectors
{
    internal class DbConnector : IDbConnector
    {
        public IList<Dictionary<string, object>> GetAllPurchases()
        {
            return Database.db;
        }
    }
}