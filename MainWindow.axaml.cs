using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace LabCalculatorApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            EvalButton.Click += EvalButton_Click;
            ClearButton.Click += ClearButton_Click;
        }

        private void ClearButton_Click(object? sender, RoutedEventArgs e)
        {
            InputBox.Text = string.Empty;
            ResultBlock.Text = "(натисніть 'Оцінити')";
        }

        private void EvalButton_Click(object? sender, RoutedEventArgs e)
        {
            var expr = InputBox.Text ?? string.Empty;
            if (string.IsNullOrWhiteSpace(expr))
            {
                ResultBlock.Text = "Введіть вираз.";
                return;
            }

            try
            {
                var res = Calculator.Evaluate(expr);
                if (res is bool b)
                    ResultBlock.Text = b ? "true" : "false";
                else if (res is double d)
                {
                    // Якщо значення є числом, але у вашому варіанті очікується логічний результат,
                    // користувач сам вирішить — ми відобразимо число.
                    ResultBlock.Text = d.ToString();
                }
                else
                    ResultBlock.Text = res?.ToString() ?? "(null)";
            }
            catch (Exception ex)
            {
                ResultBlock.Text = "Помилка: " + ex.Message;
            }
        }
    }
}
