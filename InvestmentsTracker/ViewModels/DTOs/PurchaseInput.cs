using System.ComponentModel;

namespace InvestmentsTracker.ViewModels.DTOs
{
    public class PurchaseInput : INotifyPropertyChanged
    {
        private string? _soldSharesCountText;
        public string? SoldSharesCountText
        {
            get => _soldSharesCountText;
            set
            {
                if (_soldSharesCountText != value)
                {
                    _soldSharesCountText = value;
                    OnPropertyChanged();
                }
            }
        }

        private string? _soldSharesPriceText;
        public string? SoldSharesPriceText
        {
            get => _soldSharesPriceText;
            set
            {
                if (_soldSharesPriceText != value)
                {
                    _soldSharesPriceText = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
