using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ShirleyBas_BMICalculator
{
	public class BmiCalculatorViewModel : INotifyPropertyChanged
	{
		private string _weightInput = "";
		private string _heightInput = "";
		private string _bmiResultText = "Enter your data";
		private Color _bmiResultColor = Colors.White;
		private string _activeInput = "Weight";

		public string WeightInput
		{
			get => _weightInput;
			set => SetProperty(ref _weightInput, value);
		}

		public string HeightInput
		{
			get => _heightInput;
			set => SetProperty(ref _heightInput, value);
		}

		public string BmiResultText
		{
			get => _bmiResultText;
			set => SetProperty(ref _bmiResultText, value);
		}

		public Color BmiResultColor
		{
			get => _bmiResultColor;
			set => SetProperty(ref _bmiResultColor, value);
		}

		public ICommand NumberCommand { get; }
		public ICommand ClearCommand { get; }
		public ICommand BackspaceCommand { get; }
		public ICommand DecimalCommand { get; }
		public ICommand CalculateCommand { get; }
		public ICommand SetActiveInputCommand { get; }

		public BmiCalculatorViewModel()
		{
			NumberCommand = new Command<string>(OnNumberPressed);
			ClearCommand = new Command(OnClearPressed);
			BackspaceCommand = new Command(OnBackspacePressed);
			DecimalCommand = new Command<string>(OnDecimalPressed);
			CalculateCommand = new Command(OnCalculatePressed);
			SetActiveInputCommand = new Command<string>(OnSetActiveInput);
		}

		private void OnSetActiveInput(string inputTarget)
		{
			_activeInput = inputTarget;
		}

		private void OnNumberPressed(string number)
		{
			if (_activeInput == "Weight")
			{
				if (WeightInput == "0" && number != ".") { WeightInput = number; }
				else { WeightInput += number; }
			}
			else if (_activeInput == "Height")
			{
				if (HeightInput == "0" && number != ".") { HeightInput = number; }
				else { HeightInput += number; }
			}
		}

		private void OnClearPressed()
		{
			WeightInput = "";
			HeightInput = "";
			BmiResultText = "Enter your data";
			BmiResultColor = Colors.White;
		}

		private void OnBackspacePressed()
		{
			string current = _activeInput == "Weight" ? WeightInput : HeightInput;
			if (current.Length > 0)
			{
				string newValue = current.Remove(current.Length - 1);
				if (_activeInput == "Weight")
				{
					WeightInput = newValue;
				}
				else
				{
					HeightInput = newValue;
				}
			}
		}

		private void OnDecimalPressed(string decimalChar)
		{
			if (_activeInput == "Weight" && !WeightInput.Contains("."))
			{
				WeightInput += decimalChar;
			}
			else if (_activeInput == "Height" && !HeightInput.Contains("."))
			{
				HeightInput += decimalChar;
			}
		}

		private void OnCalculatePressed()
		{
			if (double.TryParse(WeightInput, out double weight) && double.TryParse(HeightInput, out double height) && height > 0)
			{
				double heightInMeters = height / 100.0;
				double bmi = weight / (heightInMeters * heightInMeters);

				string category = GetBmiCategory(bmi);
				BmiResultColor = GetBmiColor(bmi);

				BmiResultText = $"{bmi:F1} - {category}";
			}
			else
			{
				BmiResultText = "Invalid Input";
				BmiResultColor = Colors.Red;
			}
		}

		private string GetBmiCategory(double bmi)
		{
			if (bmi < 18.5) return "Underweight";
			if (bmi < 25) return "Normal Weight";
			if (bmi < 30) return "Overweight";
			return "Obese";
		}

		private Color GetBmiColor(double bmi)
		{
			if (bmi < 18.5) return Colors.DeepSkyBlue;     
			if (bmi < 25) return Colors.ForestGreen;      
			if (bmi < 30) return Colors.Orange;    
			return Colors.IndianRed;                 
		}

		public event PropertyChangedEventHandler PropertyChanged;

		protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
		{
			if (EqualityComparer<T>.Default.Equals(backingStore, value))
				return false;

			backingStore = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
			return true;
		}
	}
}