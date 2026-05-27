using Obuv2.AppData;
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

namespace Obuv2.Pages
{
    /// <summary>
    /// Interaction logic for SignIn.xaml
    /// </summary>
    public partial class SignIn : Page
    {
        public SignIn() {InitializeComponent();}

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Nav.Caption.Text = "Авторизация";
            Nav.CurrentUser = null;
        }

        //Реализация входа через кнопку "Войти как гость"
        private void SignInGuestBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new ProductsPage());
            Nav.CurrentUser = null;
        }

        //Реализация входа через кнопку "Войти"
        private void SignInBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.CurrentUser = Connection.Context.Users.FirstOrDefault(x=> x.UserLogin == Login.Text && x.UserPassword == Password.Password);
            if (Nav.CurrentUser != null)    {Nav.MainFrame.Navigate(new ProductsPage());}
            else{MessageBox.Show("Неверный логин/пароль");}
        }
    }
}
