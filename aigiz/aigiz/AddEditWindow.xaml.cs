using System.Windows;

namespace aigiz
{
    public partial class AddEditWindow : Window
    {
        private GlobalFoodEntities _db = new GlobalFoodEntities();
        private Заказы _currentOrder;

        public AddEditWindow(Заказы selectedOrder)
        {
            InitializeComponent();
            // Получаем объект из базы, чтобы изменения применились к нему
            _currentOrder = _db.Заказы.Find(selectedOrder.ID_Заказа);
            this.DataContext = _currentOrder;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _db.SaveChanges(); // Сохранение изменений в БД
                this.DialogResult = true;
                this.Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }
    }
}