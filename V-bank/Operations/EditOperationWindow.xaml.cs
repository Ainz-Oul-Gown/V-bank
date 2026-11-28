using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace V_bank.Operations
{
    /// <summary>
    /// Логика взаимодействия для EditOperationWindow.xaml
    /// </summary>
    public partial class EditOperationWindow : Window
    {
        int id;
        public EditOperationWindow(int operationId)
        {
            InitializeComponent();
            id = operationId;
            LoadZaemIds();
            LoadOperationData(operationId); // Загружаем данные операции
        }

        private void LoadOperationData(int operationId)
        {
            string query = $"SELECT * FROM Operations WHERE operation_id = {operationId}";
            DataTable operationData = DB_V_bank.SelectSql(query);

            if (operationData.Rows.Count > 0)
            {
                DataRow row = operationData.Rows[0];
                // Устанавливаем значения в элементы управления
                ZaemIdComboBox.SelectedValue = row["zaem_id"];
                SummaTextBox.Text = row["summa"].ToString();
                DateDatePicker.SelectedDate = (DateTime)row["date"];
            }
        }

        private void LoadZaemIds()
        {
            DataTable clients = DB_V_bank.SelectSql("SELECT zaem_id FROM Zaem");
            ZaemIdComboBox.ItemsSource = clients.DefaultView;
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            int zaemId;
            if (!int.TryParse(ZaemIdComboBox.SelectedValue?.ToString(), out zaemId))
            {
                MessageBox.Show("Выберите ID займа из списка.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            decimal summa;
            if (!decimal.TryParse(SummaTextBox.Text, out summa))
            {
                MessageBox.Show("Введите корректную сумму платежа.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DateTime date = DateDatePicker.SelectedDate ?? DateTime.Now;
            string query = $"UPDATE Operations SET zaem_id = '{zaemId}', summa = '{summa.ToString(CultureInfo.InvariantCulture)}', date = '{date:yyyy-MM-dd}' WHERE operation_id = {id}";

            DB_V_bank.CommandSql(query);
            this.Close();
        }
    }
}
