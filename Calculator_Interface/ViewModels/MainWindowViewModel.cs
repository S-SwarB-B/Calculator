using Calculator_Library;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;

namespace Calculator_Interface.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string _bar = "";

        [ObservableProperty]
        private string _resultBar = "";

        [ObservableProperty]
        private double _firstNumber;

        [ObservableProperty]
        private double _secondNumber;

        [ObservableProperty]
        private string? _commandParameter = "";

        [ObservableProperty]
        private bool _blocker = true;

        [ObservableProperty]
        private bool _blockerResult = false;

        [RelayCommand]
        private void NumberPanel(string value)
        {
            if (value == ",")
            {
                if (!Bar.Contains(","))
                {
                    Bar += value;
                }
            }
            else
            {
                Bar += value;
            }
        }

        [RelayCommand]
        private void Command(string value) {
            if (Bar != "")
            {
                CommandParameter = value;
                FirstNumber = Convert.ToDouble(Bar);
                Bar = "";
                Blocker = false;
                BlockerResult = true;
            }

            switch (CommandParameter)
            {
                case "\\|":
                    ResultBar = Convert.ToString(DegreeOperations.Sqrt(FirstNumber));
                    Blocker = true;
                    BlockerResult = false;
                    break;
                case "SIN":
                    ResultBar = Convert.ToString(SinOperations.Sin(FirstNumber));
                    Blocker = true;
                    BlockerResult = false;
                    break;
                case "CTG":
                    ResultBar = Convert.ToString(SinOperations.Ctg(FirstNumber));
                    Blocker = true;
                    BlockerResult = false;
                    break;
                default: break;
            } 
        }


        [RelayCommand]
        private void Result()
        {
            SecondNumber = Convert.ToDouble(Bar);
            Bar = "";
            BlockerResult = false;
            Blocker = true;

            switch (CommandParameter)
            {
                case "+":
                    ResultBar = Convert.ToString(StandartOperations.Summ(FirstNumber, SecondNumber));
                    break;
                case "-":
                    ResultBar = Convert.ToString(StandartOperations.Diff(FirstNumber, SecondNumber));
                    break;
                case "*":
                    ResultBar = Convert.ToString(StandartOperations.Mult(FirstNumber, SecondNumber));
                    break;
                case "/":
                    ResultBar = Convert.ToString(StandartOperations.Div(FirstNumber, SecondNumber));
                    break;
                case "^":
                    ResultBar = Convert.ToString(DegreeOperations.Pow(FirstNumber, SecondNumber));
                    break;
                case "%":
                    ResultBar = Convert.ToString(PercentOpertations.PercentCount(FirstNumber, SecondNumber));
                    break;
                case "LOG":
                    ResultBar = Convert.ToString(LogOperations.Log(FirstNumber, SecondNumber));
                    break;
                default: break;
            }
            CommandParameter = "";
        }
    }
}