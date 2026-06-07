namespace zadaniemaui4._4;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	private void OnAddClicked(object sender, EventArgs e) => PerformOperation('+');
	private void OnSubtractClicked(object sender, EventArgs e) => PerformOperation('–');
	private void OnMultiplyClicked(object sender, EventArgs e) => PerformOperation('×');
	private void OnDivideClicked(object sender, EventArgs e) => PerformOperation('÷');

	private void PerformOperation(char operation)
	{
		errorLabel.Text = "";
		resultLabel.Text = "";

		if (string.IsNullOrWhiteSpace(number1Entry.Text) || string.IsNullOrWhiteSpace(number2Entry.Text))
		{
			errorLabel.Text = "Wypełnij oba pola!";
			return;
		}

		if (!double.TryParse(number1Entry.Text, out double num1) || !double.TryParse(number2Entry.Text, out double num2))
		{
			errorLabel.Text = "Wpisz poprawne liczby!";
			return;
		}

		double result = 0;

		if (operation == '+')
		{
			result = num1 + num2;
		}
		else if (operation == '–')
		{
			result = num1 - num2;
		}
		else if (operation == '×')
		{
			result = num1 * num2;
		}
		else if (operation == '÷')
		{
			if (num2 == 0)
			{
				errorLabel.Text = "Nie można dzielić przez zero!";
				return;
			}
			result = num1 / num2;
		}

		resultLabel.Text = $"{num1:F2} {operation} {num2:F2} = {result:F2}";
	}
}