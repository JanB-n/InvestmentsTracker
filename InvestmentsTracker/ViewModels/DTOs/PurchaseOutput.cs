using System.ComponentModel;

namespace InvestmentsTracker.ViewModels.DTOs
{
    public class PurchaseOutput : INotifyPropertyChanged
    {
        private double _remainingShares;
        public double RemainingShares
        {
            get => _remainingShares;
            set
            {
                if (_remainingShares != value)
                {
                    _remainingShares = value;
                    OnPropertyChanged();
                }
            }
        }

        private double _costBasisSoldShares;
        public double CostBasisSoldShares
        {
            get => _costBasisSoldShares;
            set
            {
                if (_costBasisSoldShares != value)
                {
                    _costBasisSoldShares = value;
                    OnPropertyChanged();
                }
            }
        }

        private double _costBasisRemainingShares;
        public double CostBasisRemainingShares
        {
            get => _costBasisRemainingShares;
            set
            {
                if (_costBasisRemainingShares != value)
                {
                    _costBasisRemainingShares = value;
                    OnPropertyChanged();
                }
            }
        }

        private double _totalProfit;
        public double TotalProfit
        {
            get => _totalProfit;
            set
            {
                if (_totalProfit != value)
                {
                    _totalProfit = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
