namespace InvestmentsTracker.ViewModels.Validators
{
    public class InputValidator
    {
        public bool validate(string? soldSharesCountText, string? soldSharesPriceText, out int soldSharesCount, out double soldSharesPrice)
        {
            bool isCount = int.TryParse(soldSharesCountText, out int count);
            bool isPrice = double.TryParse(soldSharesPriceText, out double price);

            if (!isCount ||  !isPrice)
            {
                soldSharesCount = 0;
                soldSharesPrice = 0;
                return false;
            }
                

            soldSharesCount = count;
            soldSharesPrice = price;

            if (soldSharesCount >= 0 && soldSharesPrice >= 0)
                return true;

            return false;
        }
    }
}
