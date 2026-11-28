using System.Windows;
using System.Windows.Controls;

namespace V_bank
{
    public partial class AddClientWindow : Window
    {
        public AddClientWindow()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            string fullname = FullNameTextBox.Text;
            string phone = PhoneTextBox.Text;

            // Получение выбранного банка из ComboBox
            string mainBank = MainBankComboBox.SelectedItem != null
                ? (MainBankComboBox.SelectedItem as ComboBoxItem).Content.ToString()
                : ""; // Если ничего не выбрано, то пустая строка

            bool isVIP = IsVIPCheckBox.IsChecked ?? false;

            string query = $@"
                INSERT INTO Clients (fullname, phone, main_bank, isVIP)
                VALUES (
                    N'{fullname}', 
                    N'{phone}', 
                    N'{mainBank}', 
                    {(isVIP ? 1 : 0)} 
                )";

            DB_V_bank.CommandSql(query);

            this.Close();
        }
    }
}