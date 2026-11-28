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
using V_bank.Zaem;

namespace V_bank
{
    /// <summary>
    /// Логика взаимодействия для ZaemPage.xaml
    /// </summary>
    public partial class ZaemPage : Page
    {
        public ZaemPage()
        {
            InitializeComponent();
        }
        private void UpdateZaemDataGrid()
        {
            DataTable zaemData = DB_V_bank.SelectSql("SELECT * FROM Zaem");
            List<ZaemData> zaemDataList = new List<ZaemData>();

            foreach (DataRow row in zaemData.Rows)
            {
                decimal sum = DB_V_bank.CalculateSummaOst(
                        (string)row["status"],
                        (int)row["zaem_id"],
                        (DateTime)row["zaem_date"],
                        (decimal)row["zaem_summa"],
                        (int)row["client_id"]);

                ZaemData zaem = new ZaemData()
                {
                    ZaemId = (int)row["zaem_id"],
                    ZaemDate = (DateTime)row["zaem_date"],
                    ZaemSumma = (decimal)row["zaem_summa"],
                    Descriptions = row["descriptions"].ToString(),
                    Status = row["status"].ToString(),
                    ClientId = (int)row["client_id"],
                    SummaOst = sum
                };

                

                string query = "UPDATE Zaem SET [summa_ost] = " + sum.ToString().Replace(',', '.') + " WHERE [zaem_id] = " + (int)row["zaem_id"];
                DB_V_bank.CommandSql(query);

                zaemDataList.Add(zaem);
            }

            ZaemDataGrid.ItemsSource = zaemDataList;
            
        }

        private void AddZaemBtn_Click(object sender, RoutedEventArgs e)
        {
            AddZaemWindow addZaemWindow = new AddZaemWindow();
            addZaemWindow.ShowDialog();

            // После закрытия AddZaemWindow обновите ZaemDataGrid
            UpdateZaemDataGrid();
        }

        private void EditZaemBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void DeleteZaemBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ZaemDataGrid.SelectedItems.Count > 0)
            {
                if (MessageBox.Show("Вы уверены, что хотите удалить выбранный заем?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    // Изменяем цикл foreach, чтобы не использовать 'is { }'
                    for (int i = 0; i < ZaemDataGrid.SelectedItems.Count; i++)
                    {
                        var selectedItem = ZaemDataGrid.SelectedItems[i];

                        if (selectedItem.GetType().GetProperty("ZaemId")?.GetValue(selectedItem) is int zaem_id)
                        {
                            string query1 = "DELETE FROM Operations WHERE zaem_id = " + zaem_id;
                            string query = "DELETE FROM Zaem WHERE zaem_id = " + zaem_id;
                            DB_V_bank.CommandSql(query1);
                            DB_V_bank.CommandSql(query);
                        }
                    }

                    UpdateZaemDataGrid();
                }
            }
            else
            {
                MessageBox.Show("Выберите операцию для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void CancelZaemBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void SaveZaemBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            UpdateZaemDataGrid();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateZaemDataGrid();
        }
    }
}
