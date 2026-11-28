using System;
using System.Collections.Generic;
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
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using V_bank.Archive.Operations;

namespace V_bank
{
    public static class DB_V_bank
    {
        public static string ConnectSQL = ConfigurationManager.ConnectionStrings["V_bankDB"]?.ConnectionString ?? @"server=localhost\SQLEXPRESS;Trusted_Connection=Yes;Database=V_bankDB;";


        public static DataTable SelectSql(string query)
        {
            using (SqlConnection connection = new SqlConnection(ConnectSQL))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable("dataBase");
                        sqlDataAdapter.Fill(dataTable);
                        connection.Close();
                        return dataTable;
                    }
                }
            }
        }
        public static void CommandSql(string query)
        {
            using (SqlConnection connection = new SqlConnection(ConnectSQL))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
        }
        public static decimal CalculateSummaOst(string status, int zaemId, DateTime zaemDate, decimal zaemSumma, int clientId)
        {
            if(status == "Закрыт")
            {
                DataTable qq = SelectSql($"SELECT summa_ost FROM Zaem WHERE client_id = "+ clientId +"AND zaem_id = "+zaemId );
                return (decimal)qq.Rows[0][0];
            }

            DataTable operationsData = SelectSql($"SELECT * FROM Operations WHERE zaem_id = {zaemId}");
            bool isVip = (int)SelectSql($"SELECT isVIP FROM Clients WHERE client_id = {clientId}").Rows[0][0] == 1;

            decimal summaOst = zaemSumma;
            DateTime currentDate = DateTime.Today;

            if (isVip && operationsData.Rows.Count > 0)
            {
                DateTime prevDate = zaemDate;
                foreach (DataRow operation in operationsData.Rows)
                {
                    DateTime operationDate = (DateTime)operation["date"];
                    decimal operationSumma = (decimal)operation["summa"];

                    // Расчет дней без округления
                    int days = (int)(operationDate - prevDate).TotalDays;

                    summaOst += CalculatePercent(summaOst, days);
                    summaOst -= operationSumma;

                    prevDate = operationDate;
                }

                int daysFromLastOperation = (int)(currentDate - prevDate).TotalDays;
                summaOst += CalculatePercent(summaOst, daysFromLastOperation);
            }
            else
            {
                // Для не VIP клиентов или при отсутствии операций - простой процент
                int totalDays = (int)(currentDate - zaemDate).TotalDays;
                summaOst += CalculatePercent(zaemSumma, totalDays);
                foreach (DataRow operation in operationsData.Rows)
                {
                    summaOst -= (decimal)operation["summa"];
                }
            }
             if(summaOst <= 0)
            {
                CommandSql("UPDATE Zaem SET [status] = 'Закрыт', [close_date] = '" +  currentDate.ToString("yyyy-MM-dd")+"' WHERE client_id = "+clientId);
            }
            
            return summaOst;
        }

        // Вспомогательный метод (без изменений)
        private static decimal CalculatePercent(decimal summa, int days)
        {
            double yearPercent = 0.2;
            return Math.Round((summa * (decimal)(yearPercent / 365 * days)), 2);
        }

        public static void ArchiveOperations(int operation_id, int zaem_id, string summa, string date, string status)
        {
            if(status == "Закрыт")
            {
                string query = "INSERT INTO ArchiveOperations (zaem_id, summa, date) VALUES ( " + zaem_id + ", " + summa.Replace(',', '.') + ", '" + date + "')";
                MessageBox.Show(query);
                CommandSql(query);
                CommandSql("DELETE FROM Operations WHERE operation_id = " + operation_id);
            }
        }
    }
        public partial class MainWindow : Window
    {
        public ZaemPage ZaemPage { get; set; }
        public OperationsPage OperationsPage { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            ZaemPage = new ZaemPage();
            OperationsPage = new OperationsPage();
            MainContentFrame.Navigate(new ClientsPage());
        }

        private void clients_btn_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(new ClientsPage());
        }

        private void operations_btn_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(OperationsPage);
        }

        private void Zaem_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(ZaemPage);
        }

        private void archiveOperations_btn_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(new ArchiveOperationsPage());
        }
    }
}
