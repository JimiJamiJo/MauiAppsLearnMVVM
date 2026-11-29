using System.Windows.Input;

namespace ViewModels
{
    public class CalculatorViewModel : BaseViewModel
    {
        private string _number1 = string.Empty;
        private string _number2 = string.Empty;
        private string _result = "0";

        public string Number1
        {
            get => _number1;
            set
            {
                if (_number1 != value)
                {
                    _number1 = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Number2
        {
            get => _number2;
            set
            {
                if (_number2 != value)
                {
                    _number2 = value;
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

        public ICommand AddCommand { get; }
        public ICommand SubtractCommand { get; }
        public ICommand MultiplyCommand { get; }
        public ICommand DivideCommand { get; }

        public CalculatorViewModel()
        {
            Title = "מחשבון מתמטיקה";
            AddCommand = new Command(async () => await Calculate("+"));
            SubtractCommand = new Command(async () => await Calculate("-"));
            MultiplyCommand = new Command(async () => await Calculate("*"));
            DivideCommand = new Command(async () => await Calculate("/"));
        }

        private async Task Calculate(string operation)
        {
            bool firstIsValid = double.TryParse(Number1, out double number1);
            bool secondIsValid = double.TryParse(Number2, out double number2);

            if (!firstIsValid || !secondIsValid)
            {
                await ShowAlertAsync("קלט לא תקין", "אנא הכנס מספרים תקינים בשתי התיבות", "אישור");
                return;
            }

            double result;

            switch (operation)
            {
                case "+":
                    result = number1 + number2;
                    break;
                case "-":
                    result = number1 - number2;
                    break;
                case "*":
                    result = number1 * number2;
                    break;
                case "/":
                    if (number2 == 0)
                    {
                        Result = "שגיאה";
                        await ShowAlertAsync("שגיאה", "לא ניתן לחלק באפס!", "אישור");
                        return;
                    }
                    result = number1 / number2;
                    break;
                default:
                    return;
            }

            Result = result.ToString();
        }
    }
}
