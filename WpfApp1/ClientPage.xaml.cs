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
using System.Data.Entity;
namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для ClientPage.xaml
    /// </summary>
    public partial class ClientPage : Page
    {
        public ClientPage()
        {
            InitializeComponent();
            var currentClient = Tuhvatshin_KREntities.GetContext().Client.ToList();
            ClientListView.ItemsSource = currentClient;
            TypeCombo.SelectedIndex = 0;
            Update();
        }
        public void Update()
        {
            var currentClient = Tuhvatshin_KREntities.GetContext().Client.ToList();

            if (TypeCombo.SelectedIndex == 1)
                currentClient = currentClient.Where(p => p.GenderCode == "ж").ToList();
            if (TypeCombo.SelectedIndex == 2)
                currentClient = currentClient.Where(p => p.GenderCode == "м").ToList();

            if (SortCombo.SelectedIndex != 0)
            {
                if (SortCombo.SelectedIndex == 1)
                    currentClient = currentClient.OrderBy(p => p.LastName).ToList();
                if (SortCombo.SelectedIndex == 2)
                    currentClient = currentClient.OrderBy(p => p.ClientService?.Max(cs => cs.StartTime) ?? DateTime.MinValue).ToList();
                if (SortCombo.SelectedIndex == 3)
                    currentClient = currentClient.OrderByDescending(p => p.VisitsCount).ToList();
            }
                
            string CleanPhoneNumber(string Phone)
            {
                return Phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "").Replace("+", "");
            }
            currentClient = currentClient.Where(p => p.LastName.ToLower().Contains(TBoxSearch.Text.ToLower()) ||
            CleanPhoneNumber(p.Phone).Contains(CleanPhoneNumber(TBoxSearch.Text)) ||
            p.FirstName.ToLower().Contains(TBoxSearch.Text.ToLower()) ||
            p.Patronymic.ToLower().Contains(TBoxSearch.Text.ToLower()) ||
            p.Email.ToLower().Contains(TBoxSearch.Text.ToLower())).ToList();
            ClientListView.ItemsSource = currentClient;
        }
        private void TBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            Update();
        }

        private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Update();
        }

        private void TypeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Update();
        }
    }
}
