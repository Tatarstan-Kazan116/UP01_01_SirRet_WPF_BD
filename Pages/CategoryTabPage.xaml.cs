using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP01.Pages
{
    public partial class CategoryTabPage : Page
    {
        public CategoryTabPage()
        {
            InitializeComponent();
            Loaded += (s, e) => UpdateData();
        }

        private void UpdateData()
        {
            if (!IsInitialized || DgCategories == null) return;

            var q = Core.Context.Category.AsQueryable();

            if (!string.IsNullOrWhiteSpace(TbFilter?.Text))
                q = q.Where(c => c.Name.ToLower().Contains(TbFilter.Text.ToLower()));

            if (CbSort != null)
            {
                DgCategories.ItemsSource = CbSort.SelectedIndex == 0
                    ? q.OrderBy(c => c.Name).ToList()
                    : q.OrderByDescending(c => c.Name).ToList();
            }
            else
            {
                DgCategories.ItemsSource = q.OrderBy(c => c.Name).ToList();
            }
        }

        private void TbFilter_TextChanged(object sender, TextChangedEventArgs e) => UpdateData();
        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateData();

        private void BtnAdd_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new AddCategoryPage(null));

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DgCategories.SelectedItem is Category selected)
                NavigationService.Navigate(new AddCategoryPage(selected));
            else
                MessageBox.Show("Выберите категорию для редактирования!");
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DgCategories.SelectedItem is Category selected)
            {
                // Проверяем связанные заказ-наряды
                var relatedPayments = Core.Context.Payment
                    .Where(p => p.CategoryID == selected.ID)
                    .ToList();

                if (relatedPayments.Count > 0)
                {
                    MessageBox.Show(
                        $"Нельзя удалить категорию \"{selected.Name}\"!\n\n" +
                        $"В ней есть {relatedPayments.Count} связанных заказ-нарядов.\n" +
                        $"Сначала удалите или переназначьте эти записи.",
                        "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (MessageBox.Show($"Удалить категорию \"{selected.Name}\"?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question)
                    == MessageBoxResult.Yes)
                {
                    try
                    {
                        Core.Context.Category.Remove(selected);
                        Core.Context.SaveChanges();
                        UpdateData();
                        MessageBox.Show("Категория удалена!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите категорию для удаления!");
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