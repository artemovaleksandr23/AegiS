using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Extensions.DependencyInjection;

namespace AeagiS
{
    public partial class MainWindow : Window
    {
        private readonly Color activeColor = (Color)ColorConverter.ConvertFromString("#FF7A7A7A");
        private readonly Color inactiveColor = (Color)ColorConverter.ConvertFromString("#FF595858");
        private readonly Color hoverColor = (Color)ColorConverter.ConvertFromString("#FF888888");

        public MainWindow()
        {
            InitializeComponent();
            
            // Уберите вызов InitializeDatabase() отсюда - он теперь в App.xaml.cs
            SetActivePanel(isLoginActive: true);
        }

        private void SetActivePanel(bool isLoginActive)
        {
            FirstButton.Background = new SolidColorBrush(isLoginActive ? activeColor : inactiveColor);
            SecondButton.Background = new SolidColorBrush(isLoginActive ? inactiveColor : activeColor);

            LoginStackPanel.Visibility = isLoginActive ? Visibility.Visible : Visibility.Collapsed;
            RegLoginStackPanel.Visibility = isLoginActive ? Visibility.Collapsed : Visibility.Visible;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            SetActivePanel(isLoginActive: false);
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            SetActivePanel(isLoginActive: true);
        }

        private void LoginButton_MouseEnter(object sender, MouseEventArgs e)
        {
            FirstButton.Background = new SolidColorBrush(hoverColor);
        }

        private void LoginButton_MouseLeave(object sender, MouseEventArgs e)
        {
            FirstButton.Background = new SolidColorBrush(
                LoginStackPanel.Visibility == Visibility.Visible ? activeColor : inactiveColor);
        }

        private void RegisterButton_MouseEnter(object sender, MouseEventArgs e)
        {
            SecondButton.Background = new SolidColorBrush(hoverColor);
        }

        private void RegisterButton_MouseLeave(object sender, MouseEventArgs e)
        {
            SecondButton.Background = new SolidColorBrush(
                RegLoginStackPanel.Visibility == Visibility.Visible ? activeColor : inactiveColor);
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = LoginInput.Text;
            string password = PasswordInput.Password;

            try
            {
                if (DatabaseHelper.LoginUser(email, password))
                {
                    var mainWindowPass = new MainPasswordWindow();
                    mainWindowPass.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch
            {
                MessageBox.Show("Ошибка доступа к базе данных. Попробуйте позже.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string email = RegInput.Text;
            string password = RegPasswordInput.Password;
            string confirm = DoubleRegPasswordInput.Password;

            if (password != confirm)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (DatabaseHelper.RegisterUser(email, password))
                {
                    MessageBox.Show("Регистрация прошла успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    SetActivePanel(isLoginActive: true);
                }
                else
                {
                    MessageBox.Show("Пользователь с таким email уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch
            {
                MessageBox.Show("Ошибка при регистрации. Попробуйте позже.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}