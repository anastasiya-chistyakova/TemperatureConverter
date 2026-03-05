using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System;
using System.Windows.Forms;

namespace TemperatureConverter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Конвертирует температуру из Цельсия в Фаренгейты
        /// </summary>
        /// <param name="celsius">Температура в градусах Цельсия</param>
        /// <returns>Температура в градусах Фаренгейта</returns>
        private double CelsiusToFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }

        /// <summary>
        /// Конвертирует температуру из Фаренгейта в Цельсий
        /// </summary>
        /// <param name="fahrenheit">Температура в градусах Фаренгейта</param>
        /// <returns>Температура в градусах Цельсия</returns>
        private double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }

        /// <summary>
        /// Обработчик кнопки конвертации из Цельсия в Фаренгейт
        /// </summary>
        private void btnCtoF_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверяем, не пустое ли поле ввода
                if (string.IsNullOrWhiteSpace(txtCelsius.Text))
                {
                    MessageBox.Show("Введите температуру в градусах Цельсия", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Пытаемся преобразовать введенное значение в число
                if (double.TryParse(txtCelsius.Text, out double celsius))
                {
                    double fahrenheit = CelsiusToFahrenheit(celsius);
                    txtFahrenheit.Text = fahrenheit.ToString("F2"); // Форматируем до 2 знаков после запятой
                }
                else
                {
                    MessageBox.Show("Введите корректное числовое значение", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик кнопки конвертации из Фаренгейта в Цельсий
        /// </summary>
        private void btnFtoC_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверяем, не пустое ли поле ввода
                if (string.IsNullOrWhiteSpace(txtFahrenheit.Text))
                {
                    MessageBox.Show("Введите температуру в градусах Фаренгейта", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Пытаемся преобразовать введенное значение в число
                if (double.TryParse(txtFahrenheit.Text, out double fahrenheit))
                {
                    double celsius = FahrenheitToCelsius(fahrenheit);
                    txtCelsius.Text = celsius.ToString("F2"); // Форматируем до 2 знаков после запятой
                }
                else
                {
                    MessageBox.Show("Введите корректное числовое значение", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик кнопки очистки полей ввода
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCelsius.Clear();
            txtFahrenheit.Clear();
            txtCelsius.Focus(); // Устанавливаем фокус на поле Цельсия
        }
    }
}