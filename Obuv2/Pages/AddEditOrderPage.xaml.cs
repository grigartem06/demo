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
    /// Логика взаимодействия для AddEditOrderPage.xaml
    /// </summary>
    public partial class AddEditOrderPage : Page
    {
        Orders Order;
        public AddEditOrderPage(Orders Order)
        {
            InitializeComponent();
            if (Order == null)
                Order = new Orders()
                {
                    Statuses = Connection.Context.Statuses.FirstOrDefault(),
                    PickUpPoints = Connection.Context.PickUpPoints.FirstOrDefault(),
                    OrderDate = DateTime.Now.Date,
                    OrderDeliveryDate = DateTime.Now.Date,
                    OrderCode = 0,
                    UserID = Nav.CurrentUser.UserID
                };
            DataContext = this.Order = Order;
            PickUpPointCmb.ItemsSource = Connection.Context.PickUpPoints.ToList();
            StatusCmb.ItemsSource = Connection.Context.Statuses.ToList();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder Errors = new StringBuilder();
            if (Order.OrderDate == null)
                Errors.AppendLine("Дата заказа не может быть пустой");
            if (Order.OrderDeliveryDate == null)
                Errors.AppendLine("Дата доставки не может быть пустой");
            if (Errors.Length > 0)
            {
                MessageBox.Show(Errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (Order.OrderID == 0)
                Connection.Context.Orders.Add(Order);
            try
            {
                Connection.Context.SaveChanges();
                Nav.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
