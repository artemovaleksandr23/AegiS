using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using AeagiS;

namespace AeagiS;



/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{

    private readonly Color activeColor = (Color)ColorConverter.ConvertFromString("#FF7A7A7A");
    private readonly Color inactiveColor = (Color)ColorConverter.ConvertFromString("#FF595858");
    private readonly Color hoverColor = (Color)ColorConverter.ConvertFromString("#FF888888");
    public MainWindow()
    {
        InitializeComponent();
        DatabaseHelper.InitializeDatabase();
        SetActivePanel(isLoginActive: true);
    }
    private void SetActivePanel(bool isLoginActive)
    {
        // Устанавливаем цвета бордеров в зависимости от активной панели
        FirstButton.Background = new SolidColorBrush(isLoginActive ? activeColor : inactiveColor);
        SecondButton.Background = new SolidColorBrush(isLoginActive ? inactiveColor : activeColor);

        // Управление видимостью панелей
        LoginStackPanel.Visibility = isLoginActive ? Visibility.Visible : Visibility.Collapsed;
        RegLoginStackPanel.Visibility = isLoginActive ? Visibility.Collapsed : Visibility.Visible;
    }

    private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
    {

    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        // Переключение на панель регистрации
        SetActivePanel(isLoginActive: false);
    }

    private void Button_Click_1(object sender, RoutedEventArgs e)
    {
        // Переключение на панель входа
        SetActivePanel(isLoginActive: true);
    }
    private void LoginButton_MouseEnter(object sender, MouseEventArgs e)
    {
        FirstButton.Background = new SolidColorBrush(hoverColor);
    }
    private void LoginButton_MouseLeave(object sender, MouseEventArgs e)
    {
        // Возвращаем цвет в зависимости от активной панели
        FirstButton.Background = new SolidColorBrush(
            LoginStackPanel.Visibility == Visibility.Visible ? activeColor : inactiveColor);
    }
    private void RegisterButton_MouseEnter(object sender, MouseEventArgs e)
    {
        SecondButton.Background = new SolidColorBrush(hoverColor);
    }

    private void RegisterButton_MouseLeave(object sender, MouseEventArgs e)
    {
        // Возвращаем цвет в зависимости от активной панели
        SecondButton.Background = new SolidColorBrush(
            RegLoginStackPanel.Visibility == Visibility.Visible ? activeColor : inactiveColor);
    }
    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        var mainWindowPass = new MainPasswordWindow();
        string email = LoginInput.Text;
        string password = PasswordInput.Password;

        if (DatabaseHelper.LoginUser(email, password))
        {
            mainWindowPass.Show();
            this.Close();
        }
        else
        {
            MessageBox.Show("Неверный логин или пароль.");
        }
    }
    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        string email = RegInput.Text;
        string password = RegPasswordInput.Password;
        string confirm = DoubleRegPasswordInput.Password;

        if (password != confirm)
        {
            MessageBox.Show("Пароли не совпадают!");
            return;
        }

        if (DatabaseHelper.RegisterUser(email, password))
        {
            MessageBox.Show("Регистрация прошла успешно!");
            SetActivePanel(isLoginActive: true);
        }
        else
        {
            MessageBox.Show("Ошибка: пользователь уже существует или база данных недоступна.");
        }
    }



}