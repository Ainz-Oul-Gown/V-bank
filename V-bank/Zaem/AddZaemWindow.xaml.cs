using System;
using System.Data;
using System.Windows;

namespace V_bank
{
    public partial class AddZaemWindow : Window
    {
        public AddZaemWindow()
        {
            InitializeComponent();

            // Устанавливаем текущую дату в DatePicker
            DateDatePicker.SelectedDate = DateTime.Today;
            // Загрузка списка клиентов в ComboBox
            LoadClientsToComboBox();
        }

        private void LoadClientsToComboBox()
        {
            DataTable clients = DB_V_bank.SelectSql("SELECT client_id, fullname FROM Clients");
            ClientComboBox.ItemsSource = clients.DefaultView;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Получаем данные из элементов управления
            DateTime date = DateDatePicker.SelectedDate ?? DateTime.Today;
            decimal summa;
            if (!decimal.TryParse(SummaTextBox.Text, out summa))
            {
                MessageBox.Show("Введите корректную сумму.");
                return;
            }
            string description = DescriptionTextBox.Text;
            int clientId = (int)ClientComboBox.SelectedValue;

            // SQL-запрос для вставки данных
            string query = $@"
                INSERT INTO Zaem (zaem_date, zaem_summa, descriptions, status, client_id)
                VALUES (
                    '{date.ToString("yyyy-MM-dd")}', 
                    {summa}, 
                    N'{description}', 
                    N'Открыт',
                    {clientId} 
                )";

            DB_V_bank.CommandSql(query);

            // Обновление данных в DataGrid после добавления займа
            //(this.Owner as MainWindow)?.ZaemPage.UpdateZaemDataGrid();

            this.Close();
        }
    }
}