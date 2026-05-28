using System.Linq;
using System.Windows;

namespace aigiz
{
    public partial class MainWindow : Window
    {
        private GlobalFoodEntities _db = new GlobalFoodEntities();

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            // Очищаем таблицу перед загрузкой
            DGridOrders.ItemsSource = null;

            // Проверяем, есть ли вообще данные
            var data = _db.Заказы.ToList();

            if (data.Count == 0)
            {
                MessageBox.Show("База пуста! В таблице Заказы нет записей.");
            }
            else
            {
                DGridOrders.ItemsSource = data;
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e) => LoadData();

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selected = DGridOrders.SelectedItem as Заказы;
            if (selected != null)
            {
                // Открываем окно редактирования
                new AddEditWindow(selected).ShowDialog();
                // Обязательно обновляем таблицу после закрытия окна
                LoadData();
            }
            else { MessageBox.Show("Выберите заказ!"); }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = DGridOrders.SelectedItem as Заказы;
            if (selected != null)
            {
                _db.Заказы.Remove(selected);
                _db.SaveChanges();
                LoadData();
            }
        }
    }
}