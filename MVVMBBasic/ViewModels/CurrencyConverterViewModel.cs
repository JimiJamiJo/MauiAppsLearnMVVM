using System.Windows.Input;

namespace ViewModels
{
    public class CurrencyConverterViewModel : BaseViewModel
    {
        private string _shekelsAmount = string.Empty;
        private string _selectedCurrency = "דולר ($)";
        private string _result = string.Empty;

        public List<string> Currencies { get; } = new List<string>
        {
            "דולר ($)",
            "אירו (€)",
            "ליש (£)"
        };

        public string ShekelsAmount
        {
            get => _shekelsAmount;
            set
            {
                if (_shekelsAmount != value)
                {
                    _shekelsAmount = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SelectedCurrency
        {
            get => _selectedCurrency;
            set
            {
                if (_selectedCurrency != value)
                {
                    _selectedCurrency = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Result
        {
            get => _result;
            set
            {
                if (_result != value)
                {
                    _result = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand ConvertCommand { get; }

        public CurrencyConverterViewModel()
        {
            Title = "המרת מטבעות";
            ConvertCommand = new Command(Convert);
        }

        private void Convert()
        {
            if (!double.TryParse(ShekelsAmount, out double shekels) || shekels < 0)
            {
                Result = "נא להזין סכום תקין בשקלים.";
                return;
            }

            double exchangeRate;
            string symbol;

            if (SelectedCurrency == "דולר ($)")
            {
                exchangeRate = 3.70;
                symbol = "$";
            }
            else if (SelectedCurrency == "אירו (€)")
            {
                exchangeRate = 4.00;
                symbol = "€";
            }
            else
            {
                exchangeRate = 4.70;
                symbol = "£";
            }

            double convertedAmount = shekels / exchangeRate;
            Result = $"התוצאה: {convertedAmount:F2} {symbol}";
        }
    }
}
