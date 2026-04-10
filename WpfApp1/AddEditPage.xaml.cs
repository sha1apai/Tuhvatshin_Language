using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
using Path = System.IO.Path;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {
        private Client _currentClient = new Client();
        private bool _isNewClient = false;
        public AddEditPage(Client SelectedClient)
        {
            InitializeComponent();
            if (SelectedClient != null)
            {
                _currentClient = SelectedClient;
            }
            else
            {
                _isNewClient = true;
                _currentClient.PhotoPath = "/res/picture.png";
                _currentClient.RegistrationDate = DateTime.Now;
                _currentClient.Birthday = DateTime.Now;
                var maxId = Tuhvatshin_LanguageEntities.GetContext().Client.Max(c => (int?)c.ID) ?? 0;
                _currentClient.ID = maxId + 1;
                IDLabel.Visibility = Visibility.Collapsed;
                IDTextBox.Visibility = Visibility.Collapsed;
            }
            DataContext = _currentClient;
            LoadClientData();

        }
        private void LoadClientData()
        {
            if (!string.IsNullOrEmpty(_currentClient.GenderCode))
            {
                if (_currentClient.GenderCode == "м")
                    MaleRB.IsChecked = true;
                else if (_currentClient.GenderCode == "ж")
                    FemaleRB.IsChecked = true;
            }
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (_currentClient != null)
            {
                var rb = sender as RadioButton;
                if (rb != null && rb.Tag != null)
                    _currentClient.GenderCode = rb.Tag.ToString();
            }
        }

        private void PhotoBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog myOpenFileDialog = new OpenFileDialog();
            myOpenFileDialog.Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp|All files|*.*";

            if (myOpenFileDialog.ShowDialog() == true)
            {
                try
                {
                    string sourceFile = myOpenFileDialog.FileName;
                    if (!File.Exists(sourceFile))
                    {
                        MessageBox.Show("Исходный файл не найден.");
                        return;
                    }
                    string clientsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Клиенты");
                    Directory.CreateDirectory(clientsFolder);
                    string fileName = Path.GetFileName(sourceFile);
                    string destPath = Path.Combine(clientsFolder, fileName);
                    File.Copy(sourceFile, destPath, true);
                    _currentClient.PhotoPath = $@"Клиенты\{fileName}";
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(destPath);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    LogoImage.Source = bitmap;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при копировании файла: " + ex.Message);
                }
            }
        }
        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(_currentClient.LastName))
                errors.AppendLine("Укажите фамилию");
            else
            {
                if (_currentClient.LastName.Length > 50)
                    errors.AppendLine("Фамилия не может быть длиннее 50 символов");
                if (!_currentClient.LastName.All(c => char.IsLetter(c) || c == ' ' || c == '-'))
                    errors.AppendLine("Фамилия может содержать только буквы, пробелы и дефисы");
            }
            if (string.IsNullOrWhiteSpace(_currentClient.FirstName))
                errors.AppendLine("Укажите имя");
            else
            {
                if (_currentClient.FirstName.Length > 50)
                    errors.AppendLine("Имя не может быть длиннее 50 символов");
                if (!_currentClient.FirstName.All(c => char.IsLetter(c) || c == ' ' || c == '-'))
                    errors.AppendLine("Имя может содержать только буквы, пробелы и дефисы");
            }
            if (!string.IsNullOrWhiteSpace(_currentClient.Patronymic))
            {
                if (_currentClient.Patronymic.Length > 50)
                    errors.AppendLine("Отчество не может быть длиннее 50 символов");
                if (!_currentClient.Patronymic.All(c => char.IsLetter(c) || c == ' ' || c == '-'))
                    errors.AppendLine("Отчество может содержать только буквы, пробелы и дефисы");
            }
            if (string.IsNullOrWhiteSpace(_currentClient.Email))
                errors.AppendLine("Укажите email");
            else
            {
                int atIndex = _currentClient.Email.IndexOf('@');
                int lastDotIndex = _currentClient.Email.LastIndexOf('.');

                if (_currentClient.Email.StartsWith("."))
                    errors.AppendLine("Некорректный email: не может начинаться с точки");
                if (atIndex <= 0 || atIndex == _currentClient.Email.Length - 1)
                    errors.AppendLine("Некорректный email: @ должен быть не первым и не последним символом");
                if (lastDotIndex <= atIndex || lastDotIndex == atIndex + 1 || lastDotIndex == _currentClient.Email.Length - 1)
                    errors.AppendLine("Некорректный email: точка должна идти после @ и не быть первым или последним символом в домене");
                if (atIndex > 0 && _currentClient.Email.Substring(atIndex).Count(c => c == '.') != 1)
                    errors.AppendLine("Некорректный email: после @ должна быть ровно одна точка");
                if (_currentClient.Email.Any(c => (c >= 'А' && c <= 'Я') || (c >= 'а' && c <= 'я')))
                    errors.AppendLine("Некорректный email: не должен содержать русские буквы");
                if (!_currentClient.Email.All(c => char.IsLetterOrDigit(c) || c == '@' || c == '.' || c == '-' || c == '_'))
                    errors.AppendLine("Некорректный email: может содержать только буквы, цифры, @, точку, дефис и подчеркивание");
            }
            if (string.IsNullOrWhiteSpace(_currentClient.Phone))
                errors.AppendLine("Укажите телефон");
            else
            {
                _currentClient.Phone = _currentClient.Phone.Trim();
                string cleanPhone = _currentClient.Phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "").Replace("+", "");
                if (!cleanPhone.All(char.IsDigit))
                    errors.AppendLine("Некорректный номер телефона: номер должен содержать только цифры");
                else if (cleanPhone.Length < 10 || cleanPhone.Length > 12)
                    errors.AppendLine($"Некорректный номер телефона: введено {cleanPhone.Length} цифр, разрешено от 10 до 12");
            }
            if (string.IsNullOrWhiteSpace(_currentClient.GenderCode))
                errors.AppendLine("Укажите пол");

            if (_currentClient.Birthday == null)
                _currentClient.Birthday = DateTime.Now;

            if (!string.IsNullOrWhiteSpace(_currentClient.Email))
                _currentClient.Email = _currentClient.Email.Trim();

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            if (_isNewClient)
                Tuhvatshin_LanguageEntities.GetContext().Client.Add(_currentClient);

            try
            {
                Tuhvatshin_LanguageEntities.GetContext().SaveChanges();
                MessageBox.Show("Информация сохранена");
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
    }
}
