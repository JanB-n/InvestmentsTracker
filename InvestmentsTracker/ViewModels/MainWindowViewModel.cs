using InvestmentsTracker.Models;
using InvestmentsTracker.Services;
using InvestmentsTracker.StrategyMethods;
using InvestmentsTracker.ViewModels.Commands;
using InvestmentsTracker.ViewModels.DTOs;
using InvestmentsTracker.ViewModels.Validators;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace InvestmentsTracker.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Purchase> Purchases { get; } = new ObservableCollection<Purchase>();
        public PurchaseInput Input { get; } = new PurchaseInput();
        public PurchaseOutput Output { get; } = new PurchaseOutput();
        public InputValidator Validator { get; } = new InputValidator();
        public ICommand CalculateCommand { get; }

        private readonly ICalculationService _calculationService;
        private readonly IHistoryService _historyService;

        public MainWindowViewModel(ICalculationService calculationService, IHistoryService historyService)
        {
            _calculationService = calculationService;
            _historyService = historyService;
            
            CalculateCommand = new RelayCommand(Calculate);

            AddHistory();
            
        }
        private void Calculate()
        {

            if (Validator.validate(this.Input.SoldSharesCountText, this.Input.SoldSharesPriceText, out int soldSharesCount, out double soldSharesPrice))
            {
                StrategyType selectedStrategy = StrategyType.FIFO;
                CalculationResult result = _calculationService.Calculate(soldSharesCount, soldSharesPrice, selectedStrategy);

                SetOutput(result);
            }
        }

        private void AddHistory()
        {
            IList<Purchase> history = _historyService.GetAllPurchases();
            foreach (Purchase purchase in history)
            {
                Purchases.Add(purchase);
            }
        }

        private void SetOutput(CalculationResult result)
        {
            Output.RemainingShares = result.RemainingShares;
            Output.CostBasisSoldShares = result.CostBasisSoldShares;
            Output.CostBasisRemainingShares = result.CostBasisRemainingShares;
            Output.TotalProfit = result.TotalProfit;
        }


        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        
    }
}
