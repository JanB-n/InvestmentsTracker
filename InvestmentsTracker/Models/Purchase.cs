namespace InvestmentsTracker.Models
{
    public class Purchase
    {
        public string Month { get; set; }
        public int Count { get; set; }
        public double Price { get; set; }

        public Purchase(string month, int count, double price)
        {
            this.Month = month;
            this.Count = count;
            this.Price = price;
        }
    }
}
