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
using V_bank.Operations;

namespace V_bank
{
    /// <summary>
    /// Логика взаимодействия для OperationsPage.xaml
    /// </summary>
    public partial class OperationsPage : Page
    {
        public OperationsPage()
        {
            InitializeComponent();
            
        }

        private void UpdateOperationsDataGrid()
        {
            string query = @"
        SELECT 
            o.operation_id, 
            o.zaem_id, 
            o.summa, 
            o.date,
            z.Status 
        FROM 
            Operations o
        JOIN 
            Zaem z ON o.zaem_id = z.zaem_id";

            DataTable dataTable = DB_V_bank.SelectSql(query);

            // Создаем список анонимных объектов с нужными полями
            var operations = dataTable.AsEnumerable().Select(row => new
            {
                operation_id = row.Field<int>("operation_id"),
                zaem_id = row.Field<int>("zaem_id"),
                summa = row.Field<decimal>("summa"),
                date = row.Field<DateTime>("date"),
                Status = row.Field<string>("Status")
            });

            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                // Извлекаем значения из каждой строки с явным приведением типов
                int operationId = (int)dataTable.Rows[i]["operation_id"];
                int zaemId = (int)dataTable.Rows[i]["zaem_id"];
                string summa = dataTable.Rows[i]["summa"].ToString();
                string date = dataTable.Rows[i]["date"].ToString();
                string status = (string)dataTable.Rows[i]["Status"];

                // Передаем значения в метод ArchiveOperations 
                DB_V_bank.ArchiveOperations(operationId, zaemId, summa, date, status);
            }

            OperationsDataGrid.ItemsSource = operations;
        }

        private void AddOperationBtn_Click(object sender, RoutedEventArgs e)
        {
            AddOperationWindow addOperationWindow = new AddOperationWindow();
            addOperationWindow.ShowDialog();

            // После закрытия AddZaemWindow обновите ZaemDataGrid
            UpdateOperationsDataGrid();
        }

        private void EditOperationBtn_Click(object sender, RoutedEventArgs e)
        {
            if (OperationsDataGrid.SelectedItem != null)
            {
                // Получаем выбранную операцию 
                var selectedOperation = (dynamic)OperationsDataGrid.SelectedItem;
                int operationId = selectedOperation.operation_id;

                // Создаем и отображаем окно редактирования
                EditOperationWindow editOperationWindow = new EditOperationWindow(operationId);
                if (editOperationWindow.ShowDialog() == true)
                {
                    UpdateOperationsDataGrid();
                }
            }
            else
            {
                MessageBox.Show("Выберите операцию для редактирования.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteOperationBtn_Click(object sender, RoutedEventArgs e)
        {
            if (OperationsDataGrid.SelectedItems.Count > 0)
            {
                if (MessageBox.Show("Вы уверены, что хотите удалить выбранные операции?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    // Изменяем цикл foreach, чтобы не использовать 'is { }'
                    for (int i = 0; i < OperationsDataGrid.SelectedItems.Count; i++)
                    {
                        var selectedItem = OperationsDataGrid.SelectedItems[i];

                        if (selectedItem.GetType().GetProperty("operation_id")?.GetValue(selectedItem) is int operationId)
                        {
                            string query = $"DELETE FROM Operations WHERE operation_id = {operationId}";
                            DB_V_bank.CommandSql(query);
                        }
                    }

                    UpdateOperationsDataGrid();
                }
            }
            else
            {
                MessageBox.Show("Выберите операцию для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SaveOperationBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void CancelOperationBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            UpdateOperationsDataGrid();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateOperationsDataGrid();
        }
    }
}
