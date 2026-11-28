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

namespace V_bank.Archive.Operations
{
    /// <summary>
    /// Логика взаимодействия для ArchiveOperationsPage.xaml
    /// </summary>
    public partial class ArchiveOperationsPage : Page
    {
        public ArchiveOperationsPage()
        {
            InitializeComponent();
        }
        private void UpdateArchiveOperationsDataGrid()
        {
            string query = @"
        SELECT * FROM ArchiveOperations";

            DataTable dataTable = DB_V_bank.SelectSql(query);

            // Создаем список анонимных объектов с нужными полями
            var operations = dataTable.AsEnumerable().Select(row => new
            {
                archive_operation_id = row.Field<int>("archive_operation_id"),
                zaem_id = row.Field<int>("zaem_id"),
                summa = row.Field<decimal>("summa"),
                date = row.Field<DateTime>("date"),
            });

            OperationsDataGrid.ItemsSource = operations;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateArchiveOperationsDataGrid();
        }
    }
}
