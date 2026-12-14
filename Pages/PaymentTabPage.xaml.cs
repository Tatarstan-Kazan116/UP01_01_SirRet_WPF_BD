using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP01.Pages
{
    public partial class PaymentTabPage : Page
    {
        public PaymentTabPage()
        {
            InitializeComponent();
            Loaded += (s, e) => UpdateData();
        }

        private void UpdateData()
        {
            if (!IsInitialized || DgPayments == null) return;

            var q = Core.Context.Payment.AsQueryable();

            if (!string.IsNullOrWhiteSpace(TbFilter?.Text))
                q = q.Where(p => p.Name.ToLower().Contains(TbFilter.Text.ToLower()));

            if (CbSort != null)
            {
                DgPayments.ItemsSource = CbSort.SelectedIndex == 0
                    ? q.OrderBy(p => p.Date).ToList()
                    : q.OrderByDescending(p => p.Price * p.Num).ToList();
            }
            else
            {
                DgPayments.ItemsSource = q.OrderBy(p => p.Date).ToList();
            }
        }

        private void TbFilter_TextChanged(object sender, TextChangedEventArgs e) => UpdateData();
        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateData();

        private void BtnAdd_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new AddPaymentPage(null));

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DgPayments.SelectedItem is Payment selected)
                NavigationService.Navigate(new AddPaymentPage(selected));
            else
                MessageBox.Show("Выберите заказ-наряд для редактирования!");
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DgPayments.SelectedItem is Payment selected)
            {
                if (MessageBox.Show($"Удалить заказ-наряд {selected.Name}?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question)
                    == MessageBoxResult.Yes)
                {
                    try
                    {
                        Core.Context.Payment.Remove(selected);
                        Core.Context.SaveChanges();
                        UpdateData();
                        MessageBox.Show("Заказ-наряд удалён!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите заказ-наряд для удаления!");
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            if (TbFilter != null) TbFilter.Text = "";
            if (CbSort != null) CbSort.SelectedIndex = 0;
            UpdateData();
        }
    }
}