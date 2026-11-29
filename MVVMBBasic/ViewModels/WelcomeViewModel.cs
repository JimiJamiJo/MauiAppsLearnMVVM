using System.Windows.Input;

namespace ViewModels
{
    public class WelcomeViewModel : BaseViewModel
    {
        public ICommand NavigateToCalcAgeCommand { get; }
        public ICommand NavigateToCalculatorCommand { get; }
        public ICommand NavigateToCurrencyCommand { get; }

        public WelcomeViewModel()
        {
            Title = "ברוכים הבאים";

            NavigateToCalcAgeCommand = new Command(async () =>
                await Shell.Current.GoToAsync("//CalcAge"));

            NavigateToCalculatorCommand = new Command(async () =>
                await Shell.Current.GoToAsync("//CalculatorPage"));

            NavigateToCurrencyCommand = new Command(async () =>
                await Shell.Current.GoToAsync("//CurrencyConverterPage"));
        }
    }
}
