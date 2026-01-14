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
    /// Логика взаимодействия для OprionsPage.xaml
    /// </summary>
    public partial class OprionsPage : Page
    {
        private Dictionary<string, decimal> ingredientPrices = new Dictionary<string, decimal>
        {
            { "Сыр", 50 },
            { "Бекон", 80 },
            { "Грибы", 40 },
            { "Оливки", 30 },
            { "Перец", 35 }
        };

        public OptionsPage()
        {
            InitializeComponent();
            UpdateTotalPrice();
            LoadAddedIngredients();
        }

        private void LoadAddedIngredients()
        {
            AddedIngredientsListBox.ItemsSource = MainPage.CurrentOrder.ExtraIngredients;
        }

        private void SizeRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton radioButton)
            {
                switch (radioButton.Content.ToString())
                {
                    case "Маленькая (×1)":
                        MainPage.CurrentOrder.Size = "Маленькая";
                        MainPage.CurrentOrder.SizeMultiplier = 1.0m;
                        break;
                    case "Средняя (×1.2)":
                        MainPage.CurrentOrder.Size = "Средняя";
                        MainPage.CurrentOrder.SizeMultiplier = 1.2m;
                        break;
                    case "Большая (×1.4)":
                        MainPage.CurrentOrder.Size = "Большая";
                        MainPage.CurrentOrder.SizeMultiplier = 1.4m;
                        break;
                }
                UpdateTotalPrice();
            }
        }

        private void AddIngredientButton_Click(object sender, RoutedEventArgs e)
        {
            if (IngredientComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string ingredientText = selectedItem.Content.ToString();
                string ingredientName = ingredientText.Split(' ')[0];

                if (!MainPage.CurrentOrder.ExtraIngredients.Contains(ingredientText))
                {
                    MainPage.CurrentOrder.ExtraIngredients.Add(ingredientText);
                    AddedIngredientsListBox.Items.Refresh();
                    UpdateTotalPrice();
                }
            }
        }

        private void UpdateTotalPrice()
        {
            if (MainPage.CurrentOrder.SelectedPizza == null)
                return;

            decimal basePrice = MainPage.CurrentOrder.SelectedPizza.BasePrice;
            decimal sizePrice = basePrice * MainPage.CurrentOrder.SizeMultiplier;
            decimal extrasPrice = 0;

            foreach (var ingredient in MainPage.CurrentOrder.ExtraIngredients)
            {
                string ingredientName = ingredient.Split(' ')[0];
                if (ingredientPrices.ContainsKey(ingredientName))
                {
                    extrasPrice += ingredientPrices[ingredientName];
                }
            }

            MainPage.CurrentOrder.TotalPrice = sizePrice + extrasPrice;
            TotalPriceText.Text = $"{MainPage.CurrentOrder.TotalPrice:F0}₽";
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ConfirmPage());
        }
    }
}