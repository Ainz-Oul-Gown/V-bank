using System;
using System.Collections.Generic;
using System.Data;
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
    /// Логика взаимодействия для AddOperationWindow.xaml
    /// </summary>
    public partial class AddOperationWindow : Window
    {
        public AddOperationWindow()
        {
            InitializeComponent();
            LoadZaemIds();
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
            string query = "INSERT INTO Operations (zaem_id, summa, date) VALUES (" + zaemId.ToString() + ", " + summa.ToString().Replace(',', '.') + ", '" + date.ToString("yyyy-MM-dd") + "')";

            DB_V_bank.CommandSql(query);
            this.Close();
        }
    }
}
