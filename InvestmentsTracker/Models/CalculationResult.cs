namespace InvestmentsTracker.Models
{
    public class CalculationResult
    {
        public int RemainingShares { get; set; }
       
        public double CostBasisSoldShares { get; set; }
        
        public double CostBasisRemainingShares { get; set; }
       
        public double TotalProfit { get; set; }

        public CalculationResult(int remainingShares, double costBasisSoldShares, double costBasisRemainingShares, double totalProfit)
        {
            this.RemainingShares = remainingShares;
            this.CostBasisSoldShares = costBasisSoldShares;
            this.CostBasisRemainingShares = costBasisRemainingShares;
            this.TotalProfit = totalProfit;
        }
    }
}
