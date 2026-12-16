using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP01.Pages
{
    public partial class ClientTabPage : Page
    {
        public ClientTabPage()
        {
            InitializeComponent();
            Loaded += (s, e) => UpdateData();
        }

        private void UpdateData()
        {
            if (!IsInitialized || DgClients == null) return;

            var q = Core.Context.Client.AsQueryable();

            if (!string.IsNullOrWhiteSpace(TbFilter?.Text))
                q = q.Where(c => c.FIO.ToLower().Contains(TbFilter.Text.ToLower()));

            if (CbSort != null)
            {
                DgClients.ItemsSource = CbSort.SelectedIndex == 0
                    ? q.OrderBy(c => c.FIO).ToList()
                    : q.OrderByDescending(c => c.FIO).ToList();
            }
            else
            {
                DgClients.ItemsSource = q.OrderBy(c => c.FIO).ToList();
            }
        }

        private void TbFilter_TextChanged(object sender, TextChangedEventArgs e) => UpdateData();
        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateData();

        private void BtnAdd_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new AddClientPage(null));

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DgClients.SelectedItem is Client selected)
                NavigationService.Navigate(new AddClientPage(selected));
            else
                MessageBox.Show("Выберите клиента для редактирования!");
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DgClients.SelectedItem is Client selected)
            {
                // Проверяем связанные автомобили
                var relatedCars = Core.Context.Car
                    .Where(c => c.ClientID == selected.ID)
                    .ToList();

                if (relatedCars.Count > 0)
                {
                    MessageBox.Show(
                        $"Нельзя удалить клиента {selected.FIO}!\n\n" +
                        $"У него зарегистрировано {relatedCars.Count} автомобилей.\n" +
                        $"Сначала удалите или переназначьте автомобили.",
                        "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (MessageBox.Show($"Удалить клиента {selected.FIO}?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question)
                    == MessageBoxResult.Yes)
                {
                    try
                    {
                        Core.Context.Client.Remove(selected);
                        Core.Context.SaveChanges();
                        UpdateData();
                        MessageBox.Show("Клиент удалён!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите клиента для удаления!");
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