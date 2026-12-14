using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP01.Pages
{
    public partial class AddEmployeePage : Page
    {
        private Employee _item;

        public AddEmployeePage(Employee item)
        {
            InitializeComponent();
            _item = item ?? new Employee();
            DataContext = _item;

            // Заполняем поля вручную (Mode=OneWay не обновит _item при вводе)
            TbFIO.Text = _item.FIO;
            TbPosition.Text = _item.Position;
            TbSalary.Text = _item.Salary.ToString();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // 1. Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(TbFIO.Text) || string.IsNullOrWhiteSpace(TbPosition.Text))
            {
                MessageBox.Show("Заполните ФИО и Должность!");
                return;
            }

            // 2. Проверка зарплаты на заполненность
            if (string.IsNullOrWhiteSpace(TbSalary.Text))
            {
                MessageBox.Show("Введите зарплату!");
                return;
            }

            // 3. Проверка, что введено число
            if (!decimal.TryParse(TbSalary.Text, out decimal salary))
            {
                MessageBox.Show("Зарплата должна быть числом!");
                return;
            }

            // 4. Зарплата должна быть положительной
            if (salary <= 0)
            {
                MessageBox.Show("Зарплата должна быть больше нуля!");
                return;
            }

            // 5. Лимит по нулям — считаем ТОЛЬКО целую часть
            long intPart = (long)salary;
            int zeroCount = intPart.ToString().Count(c => c == '0');
            if (zeroCount > 6)
            {
                MessageBox.Show("Слишком много нулей в зарплате! Максимум 6 нулей.");
                return;
            }

            // 6. Верхняя граница
            if (salary > 9999999.99m)
            {
                MessageBox.Show("Зарплата не может превышать 9 999 999.99!");
                return;
            }

            // 7. Присваиваем значения ТОЛЬКО после успешной валидации
            _item.FIO = TbFIO.Text;
            _item.Position = TbPosition.Text;
            _item.Salary = salary;

            try
            {
                if (_item.ID == 0)
                    Core.Context.Employee.Add(_item);

                Core.Context.SaveChanges();
                MessageBox.Show("Сохранено!");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            // Если _item был изменён через Binding (на всякий случай) — откатываем
            if (_item.ID != 0 && Core.Context.Entry(_item).State == System.Data.Entity.EntityState.Modified)
                Core.Context.Entry(_item).CurrentValues.SetValues(Core.Context.Employee.Find(_item.ID));

            NavigationService.GoBack();
        }
    }
}