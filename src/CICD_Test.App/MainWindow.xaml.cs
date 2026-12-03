using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace CICD_Test.App;

public partial class MainWindow : Window
{
    private readonly Calculator _calculator = new();

    public MainWindow()
    {
        InitializeComponent();
    }

    private void Calculate_Click(object sender, RoutedEventArgs e)
    {
        if (!double.TryParse(ATextBox.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out var a) ||
            !double.TryParse(BTextBox.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out var b))
        {
            ResultText.Text = "Invalid input";
            return;
        }

        var op = (OperationBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        try
        {
            var result = op switch
            {
                "+" => _calculator.Add(a, b),
                "-" => _calculator.Subtract(a, b),
                "*" => _calculator.Multiply(a, b),
                "/" => _calculator.Divide(a, b),
                _ => throw new InvalidOperationException("Unknown operation")
            };
            ResultText.Text = result.ToString(CultureInfo.CurrentCulture);
        }
        catch (DivideByZeroException)
        {
            ResultText.Text = "Cannot divide by zero";
        }
    }
}
