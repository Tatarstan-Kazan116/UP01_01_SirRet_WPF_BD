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
            LoadComboBoxData();

            if (_item.ID != 0)
                FillFields();
            else
                DpDate.SelectedDate = DateTime.Now;
        }

        private void LoadComboBoxData()
        {
            // Пользователи (менеджеры)
            CbUser.ItemsSource = Core.Context.User.ToList();
            CbUser.DisplayMemberPath = "FIO";

            // Категории
            CbCategory.ItemsSource = Core.Context.Category.ToList();
            CbCategory.DisplayMemberPath = "Name";

            // Сотрудники (механики)
            CbEmployee.ItemsSource = Core.Context.Employee.ToList();
            CbEmployee.DisplayMemberPath = "FIO";

            // Клиенты
            CbClient.ItemsSource = Core.Context.Client.ToList();
            CbClient.DisplayMemberPath = "FIO";
        }

        // КАСКАДНЫЙ выбор: при смене клиента обновляем список авто
        private void CbClient_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CbClient.SelectedItem is Client client)
            {
                CbCar.ItemsSource = Core.Context.Car
                    .Where(c => c.ClientID == client.ID)
                    .ToList();
                CbCar.DisplayMemberPath = "Brand";  // или "LicensePlate"
                CbCar.SelectedIndex = CbCar.Items.Count > 0 ? 0 : -1;
            }
            else
            {
                CbCar.ItemsSource = null;
            }
        }

        private void FillFields()
        {
            DpDate.SelectedDate = _item.Date;
            TbName.Text = _item.Name;
            TbNum.Text = _item.Num.ToString();
            TbPrice.Text = _item.Price.ToString();

            CbUser.SelectedItem = Core.Context.User.FirstOrDefault(u => u.ID == _item.UserID);
            CbCategory.SelectedItem = Core.Context.Category.FirstOrDefault(c => c.ID == _item.CategoryID);
            CbEmployee.SelectedItem = Core.Context.Employee.FirstOrDefault(e => e.ID == _item.EmployeeID);

            if (_item.ClientID > 0)
            {
                CbClient.SelectedItem = Core.Context.Client.FirstOrDefault(c => c.ID == _item.ClientID);
                // После выбора клиента CbCar заполнится автоматически через SelectionChanged
                if (_item.CarID > 0)
                    CbCar.SelectedItem = Core.Context.Car.FirstOrDefault(c => c.ID == _item.CarID);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // ===== 1. Валидация даты =====
            if (DpDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату!");
                return;
            }

            // ===== 2. Валидация менеджера (User) =====
            User user = CbUser.SelectedItem as User;
            if (user == null)
            {
                MessageBox.Show("Выберите менеджера!");
                return;
            }

            // ===== 3. Валидация категории =====
            Category category = CbCategory.SelectedItem as Category;
            if (category == null)
            {
                MessageBox.Show("Выберите категорию!");
                return;
            }

            // ===== 4. Валидация сотрудника =====
            Employee employee = CbEmployee.SelectedItem as Employee;
            if (employee == null)
            {
                MessageBox.Show("Выберите сотрудника!");
                return;
            }

            // ===== 5. Валидация названия услуги =====
            if (string.IsNullOrWhiteSpace(TbName.Text))
            {
                MessageBox.Show("Введите название услуги!");
                return;
            }

            // ===== 6. Валидация количества =====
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

            // ===== 7. Валидация цены =====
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

            // ===== 8. Валидация клиента =====
            Client client = CbClient.SelectedItem as Client;
            if (client == null)
            {
                MessageBox.Show("Выберите клиента!");
                return;
            }

            // ===== 9. Валидация автомобиля =====
            Car car = CbCar.SelectedItem as Car;
            if (car == null)
            {
                MessageBox.Show("Выберите автомобиль клиента!");
                return;
            }

            // ===== 10. Присваиваем значения ТОЛЬКО после успешной валидации =====
            _item.Date = DpDate.SelectedDate.Value;
            _item.UserID = user.ID;
            _item.CategoryID = category.ID;
            _item.EmployeeID = employee.ID;
            _item.ClientID = client.ID;
            _item.CarID = car.ID;
            _item.Name = TbName.Text;
            _item.Num = num;
            _item.Price = price;

            // ===== 11. Сохранение в БД =====
            try
            {
                if (_item.ID == 0)
                    Core.Context.Payment.Add(_item);

                Core.Context.SaveChanges();
                MessageBox.Show("Сохранено!");
                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => NavigationService.GoBack();
    }
}