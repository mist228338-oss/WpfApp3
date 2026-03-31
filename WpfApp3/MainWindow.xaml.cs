using System;
using System.Windows;
using System.Windows.Controls;

namespace EquationSolver
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            UpdateInfo();
        }

        private void EquationType_Changed(object sender, RoutedEventArgs e)
        {
            if (rbLinear.IsChecked == true)
            {
                linearPanel.Visibility = Visibility.Visible;
                quadraticPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                linearPanel.Visibility = Visibility.Collapsed;
                quadraticPanel.Visibility = Visibility.Visible;
            }
            UpdateInfo();
        }

        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (rbLinear.IsChecked == true)
                {
                    SolveLinearEquation();
                }
                else
                {
                    SolveQuadraticEquation();
                }
            }
            catch (Exception ex)
            {
                txtResult.Text = $"Ошибка: {ex.Message}";
                txtResult.Foreground = System.Windows.Media.Brushes.Red;
            }
        }

        private void SolveLinearEquation()
        {
            // Проверка ввода
            if (string.IsNullOrWhiteSpace(txtLinearA.Text) ||
                string.IsNullOrWhiteSpace(txtLinearB.Text))
            {
                throw new Exception("Пожалуйста, введите коэффициенты a и b");
            }

            if (!double.TryParse(txtLinearA.Text, out double a))
            {
                throw new Exception("Коэффициент a должен быть числом");
            }

            if (!double.TryParse(txtLinearB.Text, out double b))
            {
                throw new Exception("Коэффициент b должен быть числом");
            }

            string equation = $"{a:F2} * x + {b:F2} = 0";

            if (a == 0)
            {
                if (b == 0)
                {
                    txtResult.Text = $"Уравнение: {equation}\n\n" +
                                    "Уравнение имеет бесконечно много решений (0 = 0)";
                }
                else
                {
                    txtResult.Text = $"Уравнение: {equation}\n\n" +
                                    "Уравнение не имеет решений (противоречие)";
                }
            }
            else
            {
                double x = -b / a;
                txtResult.Text = $"Уравнение: {equation}\n\n" +
                                $"Решение: x = {x:F4}\n\n" +
                                $"Проверка: {a:F2} * {x:F4} + {b:F2} = {a * x + b:F4}";
            }
            txtResult.Foreground = System.Windows.Media.Brushes.Black;
        }

        private void SolveQuadraticEquation()
        {
            // Проверка ввода
            if (string.IsNullOrWhiteSpace(txtQuadA.Text) ||
                string.IsNullOrWhiteSpace(txtQuadB.Text) ||
                string.IsNullOrWhiteSpace(txtQuadC.Text))
            {
                throw new Exception("Пожалуйста, введите коэффициенты a, b и c");
            }

            if (!double.TryParse(txtQuadA.Text, out double a))
            {
                throw new Exception("Коэффициент a должен быть числом");
            }

            if (!double.TryParse(txtQuadB.Text, out double b))
            {
                throw new Exception("Коэффициент b должен быть числом");
            }

            if (!double.TryParse(txtQuadC.Text, out double c))
            {
                throw new Exception("Коэффициент c должен быть числом");
            }

            string equation = $"{a:F2} * x² + {b:F2} * x + {c:F2} = 0";

            if (a == 0)
            {
                // Это линейное уравнение
                if (b == 0)
                {
                    if (c == 0)
                    {
                        txtResult.Text = $"Уравнение: {equation}\n\n" +
                                        "Уравнение вырождается в 0 = 0\n" +
                                        "Бесконечно много решений";
                    }
                    else
                    {
                        txtResult.Text = $"Уравнение: {equation}\n\n" +
                                        "Уравнение не имеет решений (противоречие)";
                    }
                }
                else
                {
                    double x = -c / b;
                    txtResult.Text = $"Уравнение: {equation}\n\n" +
                                    "Уравнение вырождается в линейное\n" +
                                    $"Решение: x = {x:F4}";
                }
                txtResult.Foreground = System.Windows.Media.Brushes.Black;
                return;
            }

            double discriminant = b * b - 4 * a * c;

            if (discriminant > 0)
            {
                double sqrtD = Math.Sqrt(discriminant);
                double x1 = (-b + sqrtD) / (2 * a);
                double x2 = (-b - sqrtD) / (2 * a);

                txtResult.Text = $"Уравнение: {equation}\n\n" +
                                $"Дискриминант: D = {discriminant:F4}\n\n" +
                                $"Уравнение имеет два действительных корня:\n" +
                                $"x₁ = {x1:F4}\n" +
                                $"x₂ = {x2:F4}\n\n" +
                                $"Проверка:\n" +
                                $"a·x₁² + b·x₁ + c = {a * x1 * x1 + b * x1 + c:F4}\n" +
                                $"a·x₂² + b·x₂ + c = {a * x2 * x2 + b * x2 + c:F4}";
            }
            else if (Math.Abs(discriminant) < 1e-10) // D = 0 с учетом погрешности
            {
                double x = -b / (2 * a);
                txtResult.Text = $"Уравнение: {equation}\n\n" +
                                $"Дискриминант: D = 0\n\n" +
                                $"Уравнение имеет один действительный корень (два совпадающих):\n" +
                                $"x = {x:F4}\n\n" +
                                $"Проверка: a·x² + b·x + c = {a * x * x + b * x + c:F4}";
            }
            else
            {
                double realPart = -b / (2 * a);
                double imaginaryPart = Math.Sqrt(-discriminant) / (2 * a);

                txtResult.Text = $"Уравнение: {equation}\n\n" +
                                $"Дискриминант: D = {discriminant:F4} < 0\n\n" +
                                $"Уравнение имеет два комплексных корня:\n" +
                                $"x₁ = {realPart:F4} + {imaginaryPart:F4}i\n" +
                                $"x₂ = {realPart:F4} - {imaginaryPart:F4}i";
            }
            txtResult.Foreground = System.Windows.Media.Brushes.Black;
        }

        private void UpdateInfo()
        {
            if (rbLinear.IsChecked == true)
            {
                txtInfo.Text = "Линейное уравнение вида a·x + b = 0\n" +
                              "При a ≠ 0 уравнение имеет единственное решение x = -b/a";
            }
            else
            {
                txtInfo.Text = "Квадратное уравнение вида a·x² + b·x + c = 0\n" +
                              "Дискриминант D = b² - 4ac\n" +
                              "• D > 0: два различных действительных корня\n" +
                              "• D = 0: один действительный корень (два совпадающих)\n" +
                              "• D < 0: два комплексных корня";
            }
        }
    }
}