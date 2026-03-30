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
using System.Windows.Shapes;

namespace Zachet_Mirzaeva.Windows
{
    /// <summary>
    /// Логика взаимодействия для AuthorizationWindow.xaml
    /// </summary>
    public partial class AuthorizationWindow : Window
    {
        public AuthorizationWindow()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginTb.Text) || string.IsNullOrWhiteSpace(PasswordPb.Password))
            {
                MessageBox.Show("Заполните все поля", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else
            {
                var user = App.context.Users.FirstOrDefault(u => u.Login == LoginTb.Text && u.Password == PasswordPb.Password);

                if (user != null)
                {
                    MessageBox.Show($"Добро пожаловать, {user.Login}!", "Успешная авторизация", MessageBoxButton.OK, MessageBoxImage.Information);
                    MainWindows mainWindows = new MainWindows();
                    mainWindows.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
        }

        private void RegistrationBtn_Click(object sender, RoutedEventArgs e)
        {
            RegistrationWindow registrationWindow = new RegistrationWindow();
            registrationWindow.Show();
            this.Close();
        }
    }
}
