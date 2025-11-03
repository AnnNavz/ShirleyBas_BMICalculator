namespace ShirleyBas_BMICalculator
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();

			var viewModel = new BmiCalculatorViewModel();

			this.BindingContext = viewModel;
		}
    }
}
