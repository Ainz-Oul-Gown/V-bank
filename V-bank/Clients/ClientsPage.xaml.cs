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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace V_bank
{
    /// <summary>
    /// Логика взаимодействия для ClientsPage.xaml
    /// </summary>
    public partial class ClientsPage : Page
    {
        public ClientsPage()
        {
            InitializeComponent();
            UpdateClientsDataGrid();
        }
        private void UpdateClientsDataGrid()
        {
            ClientsDataGrid.ItemsSource = null;
            ClientsDataGrid.ItemsSource = DB_V_bank.SelectSql("SELECT * FROM Clients").DefaultView;
        }
        private void AddClientButton_Click(object sender, RoutedEventArgs e)
        {
            AddClientWindow addClientWindow = new AddClientWindow();
            addClientWindow.ShowDialog(); // Отображаем окно для добавления клиента

            // После закрытия AddClientWindow обновите DataGrid, 
            // если нужно (например, если клиент был добавлен)
            UpdateClientsDataGrid();
        }

        private void EditClientButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void DeleteClientButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientsDataGrid.SelectedItems.Count > 0)
            {
                for (int i = 0; i < ClientsDataGrid.SelectedItems.Count; i++)
                {
                    DataRowView dataRowView = ClientsDataGrid.SelectedItems[i] as DataRowView;
                    if (dataRowView != null)
                    {
                        // Используйте dataRowView.Row для доступа к DataRow
                        DataRow dataRow = dataRowView.Row;
                        int IdForDelete = Convert.ToInt32(dataRow[0]);
                        DataTable zaem_ids = DB_V_bank.SelectSql("SELECT zaem_id FROM Zaem WHERE client_id = "+ IdForDelete);
                        for (int q = 0; q < zaem_ids.Rows.Count; q++)
                        {
                            DB_V_bank.CommandSql("DELETE FROM Operations WHERE zaem_id = " + zaem_ids.Rows[q][0]);
                        }
                        DB_V_bank.CommandSql("DELETE FROM Zaem WHERE client_id = "+ IdForDelete);
                        DB_V_bank.CommandSql($"DELETE FROM Clients WHERE client_id = {IdForDelete}");
                    }
                }
            }
            UpdateClientsDataGrid();
        }

        private void SaveClientButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void CancelClientButton_Click(object sender, RoutedEventArgs e)
        {

        }

 
    }
}
