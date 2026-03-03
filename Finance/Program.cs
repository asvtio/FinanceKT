using System;
using System.Globalization;
using System.Threading;

namespace Financial
{
    class Program
    {
        static void Main(string[] args)
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Финансовый калькулятор");
                Console.WriteLine("1. Расчет кредита");
                Console.WriteLine("2. Конвертер валют");
                Console.WriteLine("3. Калькулятор вкладов");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите опцию (1-4): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreditCalculator();
                        break;
                    case "2":
                        CurrencyConverter();
                        break;
                    case "3":
                        DepositCalculator();
                        break;
                    case "4":
                        Console.WriteLine("Программа завершена");
                        return;
                    default:
                        Console.WriteLine("Ошибка: Неверный выбор. Нажмите любую клавишу");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void CreditCalculator()
        {
            Console.Clear();
            Console.WriteLine("Расчет кредита");

            try
            {
                decimal amount = GetPositiveDecimal("Введите сумму кредита (руб): ", 1000, 10000000);
                int months = GetPositiveInt("Введите срок кредита (месяцев): ", 1, 360);
                decimal rate = GetPositiveDecimal("Введите процентную ставку (% годовых): ", 0.1m, 99.9m);

                decimal monthlyRate = rate / 100 / 12;
                decimal annuityFactor = (decimal)Math.Pow(1 + (double)monthlyRate, months);
                decimal monthlyPayment = amount * monthlyRate * annuityFactor / (annuityFactor - 1);

                if (rate == 0)
                {
                    monthlyPayment = amount / months;
                }

                decimal totalPayment = monthlyPayment * months;
                decimal overpayment = totalPayment - amount;

                Console.WriteLine("Результаты расчета");
                Console.WriteLine($"Ежемесячный платеж: {monthlyPayment:F2} руб");
                Console.WriteLine($"Общая сумма выплат: {totalPayment:F2} руб");
                Console.WriteLine($"Переплата по кредиту: {overpayment:F2} руб");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

     
        static void CurrencyConverter()
        {
            Console.Clear();
            Console.WriteLine("Конвертер валют");
            Console.WriteLine("Доступные валюты: RUB, USD, EUR");
            Console.WriteLine("Курсы:");
            Console.WriteLine("  1 USD = 90.0 RUB");
            Console.WriteLine("  1 EUR = 98.5 RUB");
            Console.WriteLine("  1 EUR = 1.09 USD\n");

            try
            {
                string fromCurrency = GetCurrency("Введите исходную валюту (RUB/USD/EUR): ");

                string toCurrency = GetCurrency("Введите целевую валюту (RUB/USD/EUR): ");

                decimal amount = GetPositiveDecimal("Введите сумму для конвертации: ", 0.01m, 10000000);

                decimal result = ConvertCurrency(amount, fromCurrency, toCurrency);

                Console.WriteLine("Результат конвертации");
                Console.WriteLine($"{amount:F2} {fromCurrency} = {result:F2} {toCurrency}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        static void DepositCalculator()
        {
            Console.Clear();
            Console.WriteLine("Калькулятор вкладов");

            try
            {
                decimal amount = GetPositiveDecimal("Введите сумму вклада (руб): ", 1000, 10000000);
                int months = GetPositiveInt("Введите срок вклада (месяцев): ", 1, 360);
                decimal rate = GetPositiveDecimal("Введите процентную ставку (% годовых): ", 0.1m, 99.9m);

                Console.WriteLine("Выберите тип вклада:");
                Console.WriteLine("1 - Без капитализации");
                Console.WriteLine("2 - С капитализацией");
                Console.Write("Ваш выбор (1 или 2): ");

                string typeChoice = Console.ReadLine();
                bool withCapitalization = typeChoice == "2";

                decimal income = 0;
                decimal totalAmount = 0;

                if (withCapitalization)
                {
                    totalAmount = amount * (decimal)Math.Pow(1 + (double)rate / 100 / 12, months);
                    income = totalAmount - amount;
                }
                else
                {
                    income = amount * rate * months / 12 / 100;
                    totalAmount = amount + income;
                }

                Console.WriteLine("Результаты расчета");
                Console.WriteLine($"Доход по вкладу: {income:F2} руб");
                Console.WriteLine($"Итоговая сумма: {totalAmount:F2} руб");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        static decimal GetPositiveDecimal(string prompt, decimal minValue, decimal maxValue)
        {
            decimal value;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Ошибка: Поле не может быть пустым. Повторите ввод.");
                    continue;
                }

                if (!decimal.TryParse(input, NumberStyles.Any, CultureInfo.CurrentCulture, out value))
                {
                    Console.WriteLine("Ошибка: Введите корректное число. Повторите ввод.");
                    continue;
                }

                if (value < minValue || value > maxValue)
                {
                    Console.WriteLine($"Ошибка: Значение должно быть от {minValue} до {maxValue}. Повторите ввод.");
                    continue;
                }

                break;
            }
            return value;
        }

        static int GetPositiveInt(string prompt, int minValue, int maxValue)
        {
            int value;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Ошибка: Поле не может быть пустым. Повторите ввод.");
                    continue;
                }

                if (!int.TryParse(input, out value))
                {
                    Console.WriteLine("Ошибка: Введите целое число. Повторите ввод.");
                    continue;
                }

                if (value < minValue || value > maxValue)
                {
                    Console.WriteLine($"Ошибка: Значение должно быть от {minValue} до {maxValue}. Повторите ввод.");
                    continue;
                }

                break;
            }
            return value;
        }

        static string GetCurrency(string prompt)
        {
            string[] validCurrencies = { "RUB", "USD", "EUR" };

            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim().ToUpper();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Ошибка: Поле не может быть пустым. Повторите ввод.");
                    continue;
                }

                if (Array.IndexOf(validCurrencies, input) == -1)
                {
                    Console.WriteLine("Ошибка: Неподдерживаемая валюта. Допустимые валюты: RUB, USD, EUR. Повторите ввод.");
                    continue;
                }

                return input;
            }
        }

       
        static decimal ConvertCurrency(decimal amount, string fromCurrency, string toCurrency)
        {
            if (fromCurrency == toCurrency)
                return amount;

            decimal amountInRUB = fromCurrency switch
            {
                "RUB" => amount,
                "USD" => amount * 90.0m,
                "EUR" => amount * 98.5m,
                _ => throw new ArgumentException("Неподдерживаемая исходная валюта")
            };

            return toCurrency switch
            {
                "RUB" => amountInRUB,
                "USD" => amountInRUB / 90.0m,
                "EUR" => amountInRUB / 98.5m,
                _ => throw new ArgumentException("Неподдерживаемая целевая валюта")
            };
        }

       
    }
}