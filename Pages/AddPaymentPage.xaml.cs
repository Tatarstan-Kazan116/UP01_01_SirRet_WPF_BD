using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP01.Pages
{
    public partial class AddPaymentPage : Page
    {
        private Payment _item;

        public AddPaymentPage(Payment item)
        {
            InitializeComponent();
            _item = item ?? new Payment();

            // Загружаем данные в ComboBox
            LoadComboBoxData();

            // Если редактируем существующий заказ-наряд — заполняем поля
            if (_item.ID != 0)
            {
                FillFields();
            }
            else
            {
                // Новый заказ-наряд — устанавливаем текущую дату
                DpDate.SelectedDate = DateTime.Now;
            }
        }

        private void LoadComboBoxData()
        {
            // Загружаем пользователей
            var users = Core.Context.User.ToList();
            CbUser.ItemsSource = users;
            CbUser.DisplayMemberPath = "FIO";

            // Загружаем категории
            var categories = Core.Context.Category.ToList();
            CbCategory.ItemsSource = categories;
            CbCategory.DisplayMemberPath = "Name";

            // Загружаем сотрудников
            var employees = Core.Context.Employee.ToList();
            CbEmployee.ItemsSource = employees;
            CbEmployee.DisplayMemberPath = "FIO";
        }

        private void FillFields()
        {
            // Заполняем поля данными из _item
            DpDate.SelectedDate = _item.Date;
            TbName.Text = _item.Name;
            TbNum.Text = _item.Num.ToString();
            TbPrice.Text = _item.Price.ToString();

            // Выбираем текущие значения в ComboBox
            if (_item.UserID > 0)
            {
                CbUser.SelectedItem = Core.Context.User.FirstOrDefault(u => u.ID == _item.UserID);
            }

            if (_item.CategoryID > 0)
            {
                CbCategory.SelectedItem = Core.Context.Category.FirstOrDefault(c => c.ID == _item.CategoryID);
            }

            if (_item.EmployeeID > 0)
            {
                CbEmployee.SelectedItem = Core.Context.Employee.FirstOrDefault(e => e.ID == _item.EmployeeID);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // 1. Проверка обязательных полей
            if (DpDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату!");
                return;
            }

            if (CbUser.SelectedItem is not User user)
            {
                MessageBox.Show("Выберите клиента!");
                return;
            }

            if (CbCategory.SelectedItem is not Category category)
            {
                MessageBox.Show("Выберите категорию!");
                return;
            }

            if (CbEmployee.SelectedItem is not Employee employee)
            {
                MessageBox.Show("Выберите сотрудника!");
                return;
            }

            if (string.IsNullOrWhiteSpace(TbName.Text))
            {
                MessageBox.Show("Введите название услуги!");
                return;
            }

            // 2. Проверка количества
            if (string.IsNullOrWhiteSpace(TbNum.Text))
            {
                MessageBox.Show("Введите количество!");
                return;
            }

            if (!int.TryParse(TbNum.Text, out int num))
            {
                MessageBox.Show("Количество должно быть целым числом!");
                return;
            }

            if (num <= 0)
            {
                MessageBox.Show("Количество должно быть больше нуля!");
                return;
            }

            // 3. Проверка цены
            if (string.IsNullOrWhiteSpace(TbPrice.Text))
            {
                MessageBox.Show("Введите цену!");
                return;
            }

            if (!decimal.TryParse(TbPrice.Text, out decimal price))
            {
                MessageBox.Show("Цена должна быть числом!");
                return;
            }

            if (price <= 0)
            {
                MessageBox.Show("Цена должна быть больше нуля!");
                return;
            }

            // Лимит по нулям — считаем ТОЛЬКО целую часть
            long intPart = (long)price;
            int zeroCount = intPart.ToString().Count(c => c == '0');
            if (zeroCount > 5)
            {
                MessageBox.Show("Слишком много нулей в цене! Максимум 5 нулей.");
                return;
            }

            if (price > 999999.99m)
            {
                MessageBox.Show("Цена не может превышать 999 999.99!");
                return;
            }

            // 4. Присваиваем значения
            _item.Date = DpDate.SelectedDate.Value;
            _item.UserID = user.ID;
            _item.CategoryID = category.ID;
            _item.EmployeeID = employee.ID;
            _item.Name = TbName.Text;
            _item.Num = num;
            _item.Price = price;

            try
            {
                if (_item.ID == 0)
                    Core.Context.Payment.Add(_item);

                Core.Context.SaveChanges();
                MessageBox.Show("Сохранено!");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}