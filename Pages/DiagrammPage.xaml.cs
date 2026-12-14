using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms.DataVisualization.Charting;
using Excel = Microsoft.Office.Interop.Excel;
using Word = Microsoft.Office.Interop.Word;

namespace UP01.Pages
{
    public partial class DiagrammPage : Page
    {
        private Chart _chart;

        public DiagrammPage()
        {
            try
            {
                InitializeComponent();

                _chart = new Chart();
                _chart.Dock = System.Windows.Forms.DockStyle.Fill;
                _chart.ChartAreas.Add(new ChartArea("Main"));
                _chart.Series.Add(new Series("Сумма") { IsValueShownAsLabel = true });
                _chart.Legends.Add(new Legend());
                WfhChart.Child = _chart;

                var users = Core.Context.User.ToList();
                CmbUser.ItemsSource = users;
                CmbUser.DisplayMemberPath = "FIO";
                if (users.Count > 0)
                    CmbUser.SelectedIndex = 0;

                CmbType.ItemsSource = Enum.GetValues(typeof(SeriesChartType));
                if (CmbType.Items.Count > 0)
                    CmbType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка инициализации: " + ex.Message);
            }
        }

        private void UpdateChart(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                User currentUser = CmbUser.SelectedItem as User;
                if (currentUser == null) return;
                if (!(CmbType.SelectedItem is SeriesChartType chartType)) return;

                var series = _chart.Series[0];
                series.ChartType = chartType;
                series.Points.Clear();

                var categories = Core.Context.Category.ToList();
                foreach (var cat in categories)
                {
                    double? sum = Core.Context.Payment
                        .Where(p => p.UserID == currentUser.ID && p.CategoryID == cat.ID)
                        .Sum(p => (double?)(p.Price * p.Num));

                    double finalSum = sum ?? 0;
                    if (finalSum > 0)
                        series.Points.AddXY(cat.Name, finalSum);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка диаграммы: " + ex.Message);
            }
        }

        private void BtnWord_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Берём только выбранного пользователя
                User currentUser = CmbUser.SelectedItem as User;
                if (currentUser == null)
                {
                    MessageBox.Show("Выберите пользователя для экспорта!");
                    return;
                }

                // Получаем платежи только этого пользователя
                var payments = Core.Context.Payment
                    .Where(p => p.UserID == currentUser.ID)
                    .ToList();

                var app = new Word.Application { Visible = true };
                var doc = app.Documents.Add();

                // Заголовок
                var p = doc.Paragraphs.Add();
                p.Range.Text = currentUser.FIO;
                p.Range.Font.Bold = 1;
                p.Range.Font.Size = 14;
                p.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                p.Range.InsertParagraphAfter();

                if (payments.Count > 0)
                {
                    var table = doc.Tables.Add(p.Range, payments.Count + 1, 3);
                    table.Borders.Enable = 1;

                    table.Cell(1, 1).Range.Text = "Услуга";
                    table.Cell(1, 2).Range.Text = "Кол-во";
                    table.Cell(1, 3).Range.Text = "Сумма";
                    table.Rows[1].Range.Font.Bold = 1;

                    for (int i = 0; i < payments.Count; i++)
                    {
                        table.Cell(i + 2, 1).Range.Text = payments[i].Name;
                        table.Cell(i + 2, 2).Range.Text = payments[i].Num.ToString();
                        table.Cell(i + 2, 3).Range.Text =
                            (payments[i].Price * payments[i].Num).ToString("N2") + " руб.";
                    }
                }
                else
                {
                    var noData = doc.Paragraphs.Add();
                    noData.Range.Text = "Нет платежей";
                    noData.Range.InsertParagraphAfter();
                }

                MessageBox.Show("Экспорт в Word завершён!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка Word: " + ex.Message);
            }
        }
  
        private void BtnExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Берём только выбранного пользователя
                User currentUser = CmbUser.SelectedItem as User;
                if (currentUser == null)
                {
                    MessageBox.Show("Выберите пользователя для экспорта!");
                    return;
                }

                // Получаем платежи только этого пользователя
                var payments = Core.Context.Payment
                    .Where(p => p.UserID == currentUser.ID)
                    .ToList();

                var app = new Excel.Application { Visible = true };
                app.SheetsInNewWorkbook = 1;
                var wb = app.Workbooks.Add(Type.Missing);

                // Создаём один лист с именем выбранного пользователя
                Excel.Worksheet ws = wb.Worksheets.Item[1];
                string sheetName = currentUser.FIO;
                if (sheetName.Length > 31)
                    sheetName = sheetName.Substring(0, 31);
                ws.Name = sheetName;

                // Заголовки
                ws.Cells[1, 1] = "Дата";
                ws.Cells[1, 2] = "Услуга";
                ws.Cells[1, 3] = "Кол-во";
                ws.Cells[1, 4] = "Цена";
                ws.Cells[1, 5] = "Сумма";

                Excel.Range headerRange = ws.Range[ws.Cells[1, 1], ws.Cells[1, 5]];
                headerRange.Font.Bold = true;
                headerRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                // Данные
                int row = 2;
                foreach (var payment in payments)
                {
                    ws.Cells[row, 1] = payment.Date.ToString("dd.MM.yyyy");
                    ws.Cells[row, 2] = payment.Name;
                    ws.Cells[row, 3] = payment.Num;
                    ws.Cells[row, 4] = payment.Price;
                    ws.Cells[row, 5] = payment.Price * payment.Num;
                    row++;
                }

                ws.Columns.AutoFit();
                MessageBox.Show("Экспорт в Excel завершён!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка Excel: " + ex.Message);
            }
        }
    }
}