using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Пиццерия_У_Кристишки_
{
    /// <summary>
    /// Логика взаимодействия для ConfirmPage.xaml
    /// </summary>
    public partial class ConfirmPage : Page
    {
        public ConfirmPage()
        {
            InitializeComponent();
            LoadOrderDetails();
        }

        private void LoadOrderDetails()
        {
            var order = MainPage.CurrentOrder;

            PizzaNameText.Text = $"{order.SelectedPizza.Name} - {order.SelectedPizza.Description}";
            SizeText.Text = $"{order.Size} (×{order.SizeMultiplier:F1})";

            if (order.ExtraIngredients.Count > 0)
            {
                StringBuilder ingredients = new StringBuilder();
                foreach (var ingredient in order.ExtraIngredients)
                {
                    ingredients.AppendLine($"• {ingredient}");
                }
                IngredientsText.Text = ingredients.ToString();
            }
            else
            {
                IngredientsText.Text = "Нет дополнительных ингредиентов";
            }

            TotalText.Text = $"{order.TotalPrice:F0}₽";
        }

        private void CustomerNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            FinalConfirmButton.IsEnabled = !string.IsNullOrWhiteSpace(CustomerNameTextBox.Text);
        }

        private void FinalConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            MainPage.CurrentOrder.CustomerName = CustomerNameTextBox.Text;
            MainPage.CurrentOrder.PaymentMethod = (PaymentComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            string message = $"Спасибо, {MainPage.CurrentOrder.CustomerName}!\n\n" +
                            $"Ваш заказ '{MainPage.CurrentOrder.SelectedPizza.Name}' успешно оформлен.\n" +
                            $"Сумма к оплате: {MainPage.CurrentOrder.TotalPrice:F0}₽\n" +
                            $"Способ оплаты: {MainPage.CurrentOrder.PaymentMethod}\n\n" +
                            $"Приятного аппетита! 🍕";

            MessageBox.Show(message, "Заказ оформлен", MessageBoxButton.OK, MessageBoxImage.Information);

            // Возврат на главную страницу и сброс заказа
            MainPage.CurrentOrder = new PizzaOrder();
            NavigationService.Navigate(new MainPage());
        }
    }
}