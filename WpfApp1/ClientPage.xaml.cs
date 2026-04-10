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
        int CurrentPage = 1;
        int PageSize = 10;
        int TotalPages = 1;
        private List<int> Pages = new List<int>();
        public ClientPage()
        {
            InitializeComponent();
            var currentClient = Tuhvatshin_LanguageEntities.GetContext().Client.ToList();
            ClientListView.ItemsSource = currentClient;
            TypeCombo.SelectedIndex = 0;
            SortCombo.SelectedIndex = 0;
            Update();
            this.Loaded += ClientPage_Loaded;
        }

        private void ClientPage_Loaded(object sender, RoutedEventArgs e)
        {
            Update();
        }
        public void Update()
        {
            var currentClient = Tuhvatshin_LanguageEntities.GetContext().Client.ToList();

            if (TypeCombo.SelectedIndex == 1)
                currentClient = currentClient.Where(p => p.GenderCode == "ж").ToList();
            if (TypeCombo.SelectedIndex == 2)
                currentClient = currentClient.Where(p => p.GenderCode == "м").ToList();

            if (SortCombo.SelectedIndex != 0)
            {
                if (SortCombo.SelectedIndex == 1)
                    currentClient = currentClient.OrderBy(p => p.LastName).ToList();
                if (SortCombo.SelectedIndex == 2)
                    currentClient = currentClient.OrderByDescending(p =>p.LastVisit).ToList();
                if (SortCombo.SelectedIndex == 3)
                    currentClient = currentClient.OrderByDescending(p => p.VisitsCount).ToList();
            }
            if(PageCB.SelectedIndex == 0)
                PageSize = 10;
            if (PageCB.SelectedIndex == 1)
                PageSize = 50;
            if (PageCB.SelectedIndex == 2)
                PageSize = 200;
            if (PageCB.SelectedIndex == 3)
                PageSize = currentClient.Count();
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

            int TotalItems = currentClient.Count();
            TotalPages = Math.Max(1, (int)Math.Ceiling(TotalItems / (double)PageSize));
            Pages = Enumerable.Range(1, TotalPages).ToList();

            if (PageLB != null)
            {
                PageLB.ItemsSource = Pages;
                PageLB.SelectedIndex = CurrentPage - 1;
            }

            var pagedClients = currentClient.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();
            if(TBCount!=null)
                TBCount.Text = $"{TotalItems} из {Tuhvatshin_LanguageEntities.GetContext().Client.Count()}";
            ClientListView.ItemsSource = pagedClients;
            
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

        private void LeftBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentPage > 1)
                CurrentPage--;
            Update();
        }

        private void PageLB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count > 0 && int.TryParse(e.AddedItems[0].ToString(), out int selectedPage))
            {
                if (selectedPage != CurrentPage)
                {
                    CurrentPage = selectedPage;
                    Update();
                }
            }
        }

        private void RightBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentPage < TotalPages)
                CurrentPage++;
            Update();
        }

        private void PageCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Update();
        }

        private void DelBbtn_Click(object sender, RoutedEventArgs e)
        {
            var currentClient = (sender as Button).DataContext as Client;
            var currentClientServices = Tuhvatshin_LanguageEntities.GetContext().ClientService.Where(cs => cs.ClientID == currentClient.ID).ToList();
            if (currentClientServices.Any())
                MessageBox.Show("Невозможно выполнить удаление, так как у клиента есть информация о посещении");
            else
            {
                if(MessageBox.Show("Вы точно хотите выполнить удаление?","Внимание", MessageBoxButton.YesNo, MessageBoxImage.Question)==MessageBoxResult.Yes)
                    try
                    {
                        Tuhvatshin_LanguageEntities.GetContext().Client.Remove(currentClient);
                        Tuhvatshin_LanguageEntities.GetContext().SaveChanges();
                        ClientListView.ItemsSource = Tuhvatshin_LanguageEntities.GetContext().Client.ToList();
                        Update();
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show(ex.Message.ToString());
                    }
            }
        }

        private void EditBbtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage((sender as Button).DataContext as Client));
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage(null));
        }
    }
}
