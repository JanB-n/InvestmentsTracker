namespace InvestmentsTracker.Databases
{
    static class Database
    {
        public static IList<Dictionary<string, object>> db = [];

        static Database()
        {
            db.Add(new Dictionary<string, object> { { "month", "January" }, {"count", 100 }, { "price", 20 } });
            db.Add(new Dictionary<string, object> { { "month", "February" }, { "count", 150 }, { "price", 30 } });
            db.Add(new Dictionary<string, object> { { "month", "March" }, { "count", 120 }, { "price", 10 } });
        }

    }
}
