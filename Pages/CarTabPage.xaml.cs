using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP01.Pages
{
    public partial class CarTabPage : Page
    {
        public CarTabPage()
        {
            InitializeComponent();
            Loaded += (s, e) => UpdateData();
        }

        private void UpdateData()
        {
            if (!IsInitialized || DgCars == null) return;

            var q = Core.Context.Car.AsQueryable();

            if (!string.IsNullOrWhiteSpace(TbFilter?.Text))
                q = q.Where(c => c.Brand.ToLower().Contains(TbFilter.Text.ToLower()));

            if (CbSort != null)
            {
                DgCars.ItemsSource = CbSort.SelectedIndex == 0
                    ? q.OrderBy(c => c.Brand).ToList()
                    : q.OrderBy(c => c.Model).ToList();
            }
            else
            {
                DgCars.ItemsSource = q.OrderBy(c => c.Brand).ToList();
            }
        }

        private void TbFilter_TextChanged(object sender, TextChangedEventArgs e) => UpdateData();
        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateData();

        private void BtnAdd_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new AddCarPage(null));

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DgCars.SelectedItem is Car selected)
                NavigationService.Navigate(new AddCarPage(selected));
            else
                MessageBox.Show("Выберите автомобиль для редактирования!");
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DgCars.SelectedItem is Car selected)
            {
                // Проверяем связанные заказ-наряды (если есть CarID в Payment)
                var relatedPayments = Core.Context.Payment
                    .Where(p => p.CarID == selected.ID)
                    .ToList();

                if (relatedPayments.Count > 0)
                {
                    MessageBox.Show(
                        $"Нельзя удалить автомобиль {selected.Brand} {selected.Model}!\n\n" +
                        $"У него есть {relatedPayments.Count} связанных заказ-нарядов.\n" +
                        $"Сначала удалите или переназначьте эти записи.",
                        "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (MessageBox.Show($"Удалить автомобиль {selected.Brand} {selected.Model}?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question)
                    == MessageBoxResult.Yes)
                {
                    try
                    {
                        Core.Context.Car.Remove(selected);
                        Core.Context.SaveChanges();
                        UpdateData();
                        MessageBox.Show("Автомобиль удалён!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите автомобиль для удаления!");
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