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
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if(Nav.CurrentUser?.RoleID == 2)
                AddBtn.Visibility = Visibility.Visible;
            else
                AddBtn.Visibility = Visibility.Collapsed;
            OrdersLV.ItemsSource = Connection.Context.Orders.ToList();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)     {Nav.MainFrame.Navigate(new AddEditOrderPage(null));}

        private void EditBtn_Click(object sender, RoutedEventArgs e)    {Nav.MainFrame.Navigate(new AddEditOrderPage((sender as Button).DataContext as Orders));}

        private void DelBtn_Click(object sender, RoutedEventArgs e)
        {
            var DelOrder = (sender as Button).DataContext as Orders;
            try
            {
                if (MessageBox.Show("Вы действительно хотите удалить товар?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    Connection.Context.Orders.Remove(DelOrder);
                    Connection.Context.SaveChanges();
                    OrdersLV.ItemsSource = Connection.Context.Orders.ToList();
                }
            }
            catch (Exception ex)    {MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);}
        }
    }
}
