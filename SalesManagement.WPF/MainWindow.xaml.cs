using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using SalesManagement.Data.Database;
using SalesManagement.Data.Models;

namespace SalesManagement.WPF
{
    public partial class MainWindow : Window
    {
        private DatabaseManager _dbManager;
        private string _currentMode = "Buyers"; 

        public MainWindow()
        {
            InitializeComponent();
            _dbManager = new DatabaseManager();
            LoadBuyers();
        }


        private void LoadBuyers()
        {
            try
            {
                _currentMode = "Buyers";
                TitleTextBlock.Text = "📋 СПИСОК ПОКУПЦІВ";
                HideAllPanels();

                var buyers = _dbManager.GetAllBuyers();
                DataGridItems.ItemsSource = buyers;
                CountTextBlock.Text = $"Всього: {buyers.Count}";
                StatusTextBlock.Text = $"✅ Завантажено покупців: {buyers.Count}";
            }
            catch (Exception ex)
            {
                ShowError("покупців", ex);
            }
        }

        private void LoadSellers()
        {
            try
            {
                _currentMode = "Sellers";
                TitleTextBlock.Text = "👨‍💼 СПИСОК ПРОДАВЦІВ";
                HideAllPanels();

                var sellers = _dbManager.GetAllSellers();
                DataGridItems.ItemsSource = sellers;
                CountTextBlock.Text = $"Всього: {sellers.Count}";
                StatusTextBlock.Text = $"✅ Завантажено продавців: {sellers.Count}";
            }
            catch (Exception ex)
            {
                ShowError("продавців", ex);
            }
        }

        private void LoadSales()
        {
            try
            {
                _currentMode = "Sales";
                TitleTextBlock.Text = "💰 ВСІ ПРОДАЖІ";
                HideAllPanels();

                var sales = _dbManager.GetAllSales();
                DataGridItems.ItemsSource = sales;
                CountTextBlock.Text = $"Всього: {sales.Count}";

                decimal totalAmount = 0;
                foreach (var sale in sales)
                    totalAmount += sale.Amount;

                StatusTextBlock.Text = $"✅ Завантажено продажів: {sales.Count} | Загальна сума: {totalAmount:C2}";
            }
            catch (Exception ex)
            {
                ShowError("продажів", ex);
            }
        }


        private void LoadSalesBySellerMode()
        {
            _currentMode = "SalesBySeller";
            TitleTextBlock.Text = "🔍 ПРОДАЖІ КОНКРЕТНОГО ПРОДАВЦЯ";
            HideAllPanels();
            SellerSearchPanel.Visibility = Visibility.Visible;
            DataGridItems.ItemsSource = null;
            CountTextBlock.Text = "";
            TxtSellerFirstName.Text = "";
            TxtSellerLastName.Text = "";
            StatusTextBlock.Text = "📝 Введіть ім'я та прізвище продавця для пошуку";
        }

        private void SearchSalesBySeller()
        {
            try
            {
                string firstName = TxtSellerFirstName.Text.Trim();
                string lastName = TxtSellerLastName.Text.Trim();

                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
                {
                    MessageBox.Show("Будь ласка, введіть ім'я та прізвище продавця",
                        "Попередження", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var sales = _dbManager.GetSalesBySeller(firstName, lastName);
                DataGridItems.ItemsSource = sales;
                CountTextBlock.Text = $"Знайдено: {sales.Count}";

                if (sales.Count == 0)
                {
                    StatusTextBlock.Text = $"⚠️ Продавець {firstName} {lastName} не має жодного продажу";
                }
                else
                {
                    decimal totalAmount = 0;
                    foreach (var sale in sales)
                        totalAmount += sale.Amount;
                    StatusTextBlock.Text = $"✅ Знайдено продажів: {sales.Count} | Загальна сума: {totalAmount:C2}";
                }
            }
            catch (Exception ex)
            {
                ShowError("пошуку продажів продавця", ex);
            }
        }

        private void LoadSalesByAmountMode()
        {
            _currentMode = "SalesByAmount";
            TitleTextBlock.Text = "💰 ПРОДАЖІ НА СУМУ БІЛЬШЕ ВКАЗАНОЇ";
            HideAllPanels();
            AmountFilterPanel.Visibility = Visibility.Visible;
            DataGridItems.ItemsSource = null;
            CountTextBlock.Text = "";
            TxtMinAmount.Text = "";
            StatusTextBlock.Text = "📝 Введіть мінімальну суму для фільтрації";
        }

        private void FilterSalesByAmount()
        {
            try
            {
                if (!decimal.TryParse(TxtMinAmount.Text, out decimal minAmount))
                {
                    MessageBox.Show("Будь ласка, введіть коректну суму",
                        "Попередження", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var sales = _dbManager.GetSalesByAmount(minAmount);
                DataGridItems.ItemsSource = sales;
                CountTextBlock.Text = $"Знайдено: {sales.Count}";
                StatusTextBlock.Text = $"✅ Знайдено продажів на суму більше {minAmount:C2}: {sales.Count}";
            }
            catch (Exception ex)
            {
                ShowError("фільтрації", ex);
            }
        }

        private void LoadMinMaxMode()
        {
            _currentMode = "MinMax";
            TitleTextBlock.Text = "📊 НАЙДОРОЖЧА ТА НАЙДЕШЕВША ПОКУПКА ПОКУПЦЯ";
            HideAllPanels();
            BuyerSearchPanel.Visibility = Visibility.Visible;
            DataGridItems.ItemsSource = null;
            CountTextBlock.Text = "";
            TxtBuyerFirstName.Text = "";
            TxtBuyerLastName.Text = "";
            StatusTextBlock.Text = "📝 Введіть ім'я та прізвище покупця для аналізу";
        }

        private void ShowMinMaxSales()
        {
            try
            {
                string firstName = TxtBuyerFirstName.Text.Trim();
                string lastName = TxtBuyerLastName.Text.Trim();

                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
                {
                    MessageBox.Show("Будь ласка, введіть ім'я та прізвище покупця",
                        "Попередження", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var (maxSale, minSale) = _dbManager.GetMinMaxSalesByBuyer(firstName, lastName);

                if (maxSale == null && minSale == null)
                {
                    StatusTextBlock.Text = $"⚠️ Покупець {firstName} {lastName} не має жодної покупки";
                    DataGridItems.ItemsSource = null;
                    CountTextBlock.Text = "";
                    return;
                }

                var results = new List<object>();
                results.Add(new
                {
                    Тип = "НАЙДОРОЖЧА ПОКУПКА",
                    ID = maxSale.Id,
                    Сума = maxSale.Amount,
                    Дата = maxSale.FormattedDate,
                    Продавець = maxSale.SellerName
                });
                results.Add(new
                {
                    Тип = "НАЙДЕШЕВША ПОКУПКА",
                    ID = minSale.Id,
                    Сума = minSale.Amount,
                    Дата = minSale.FormattedDate,
                    Продавець = minSale.SellerName
                });

                DataGridItems.ItemsSource = results;
                CountTextBlock.Text = $"Покупець: {firstName} {lastName}";
                StatusTextBlock.Text = $"✅ Найдорожча: {maxSale.Amount:C2} | Найдешевша: {minSale.Amount:C2}";
            }
            catch (Exception ex)
            {
                ShowError("отримання даних", ex);
            }
        }

        private void LoadFirstSaleMode()
        {
            _currentMode = "FirstSale";
            TitleTextBlock.Text = "⭐ НАЙПЕРШИЙ ПРОДАЖ ПРОДАВЦЯ";
            HideAllPanels();
            FirstSalePanel.Visibility = Visibility.Visible;
            DataGridItems.ItemsSource = null;
            CountTextBlock.Text = "";
            TxtFirstSaleFirstName.Text = "";
            TxtFirstSaleLastName.Text = "";
            StatusTextBlock.Text = "📝 Введіть ім'я та прізвище продавця для пошуку";
        }

        private void ShowFirstSale()
        {
            try
            {
                string firstName = TxtFirstSaleFirstName.Text.Trim();
                string lastName = TxtFirstSaleLastName.Text.Trim();

                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
                {
                    MessageBox.Show("Будь ласка, введіть ім'я та прізвище продавця",
                        "Попередження", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var firstSale = _dbManager.GetFirstSaleBySeller(firstName, lastName);

                if (firstSale == null)
                {
                    StatusTextBlock.Text = $"⚠️ Продавець {firstName} {lastName} не має жодного продажу";
                    DataGridItems.ItemsSource = null;
                    CountTextBlock.Text = "";
                    return;
                }

                var results = new List<object>();
                results.Add(new
                {
                    ID = firstSale.Id,
                    Покупець = firstSale.BuyerName,
                    Сума = firstSale.Amount,
                    Дата = firstSale.FormattedDate
                });

                DataGridItems.ItemsSource = results;
                CountTextBlock.Text = $"Продавець: {firstName} {lastName}";
                StatusTextBlock.Text = $"✅ Перший продаж від {firstSale.FormattedDate} на суму {firstSale.Amount:C2}";
            }
            catch (Exception ex)
            {
                ShowError("отримання даних", ex);
            }
        }


        private void HideAllPanels()
        {
            SellerSearchPanel.Visibility = Visibility.Collapsed;
            AmountFilterPanel.Visibility = Visibility.Collapsed;
            BuyerSearchPanel.Visibility = Visibility.Collapsed;
            FirstSalePanel.Visibility = Visibility.Collapsed;
        }

        private void ShowError(string action, Exception ex)
        {
            MessageBox.Show($"Помилка при {action}: {ex.Message}",
                "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            StatusTextBlock.Text = $"❌ Помилка: {ex.Message}";
        }


        private void BtnBuyers_Click(object sender, RoutedEventArgs e)
        {
            LoadBuyers();
        }

        private void BtnSellers_Click(object sender, RoutedEventArgs e)
        {
            LoadSellers();
        }

        private void BtnSales_Click(object sender, RoutedEventArgs e)
        {
            LoadSales();
        }

        private void BtnSalesBySeller_Click(object sender, RoutedEventArgs e)
        {
            LoadSalesBySellerMode();
        }

        private void BtnSalesByAmount_Click(object sender, RoutedEventArgs e)
        {
            LoadSalesByAmountMode();
        }

        private void BtnMinMax_Click(object sender, RoutedEventArgs e)
        {
            LoadMinMaxMode();
        }

        private void BtnFirstSale_Click(object sender, RoutedEventArgs e)
        {
            LoadFirstSaleMode();
        }

        private void BtnSearchSeller_Click(object sender, RoutedEventArgs e)
        {
            SearchSalesBySeller();
        }

        private void BtnFilterAmount_Click(object sender, RoutedEventArgs e)
        {
            FilterSalesByAmount();
        }

        private void BtnSearchBuyer_Click(object sender, RoutedEventArgs e)
        {
            ShowMinMaxSales();
        }

        private void BtnShowFirstSale_Click(object sender, RoutedEventArgs e)
        {
            ShowFirstSale();
        }

        protected override void OnClosed(EventArgs e)
        {
            _dbManager?.Dispose();
            base.OnClosed(e);
        }
    }
}