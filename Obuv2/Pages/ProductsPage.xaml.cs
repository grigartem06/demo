using Obuv2.AppData;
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

namespace Obuv2.Pages
{
    /// <summary>
    /// Interaction logic for ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {
        public ProductsPage()   {InitializeComponent();}

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Nav.Caption.Text = "Товары";            
            if (Nav.CurrentUser != null)
                if (Nav.CurrentUser.RoleID != 1)
                    UsersStack.Visibility = Visibility.Visible;
                else
                    UsersStack.Visibility = Visibility.Collapsed;
            else
              UsersStack.Visibility = Visibility.Collapsed;
            if (Nav.CurrentUser != null)
                if (Nav.CurrentUser.RoleID == 2)
                    AddBtn.Visibility = Visibility.Visible;
            if (Nav.CurrentUser != null)
                if (Nav.CurrentUser.RoleID == 2 || Nav.CurrentUser.RoleID == 3)
                    OrderBtn.Visibility = Visibility.Visible;

            string[] sort = { "По умолчанию", "По возрастанию", "По убыванию" };
            SortCmb.ItemsSource = sort;

            var Supp = Connection.Context.Suppliers.ToList();
            Supp.Insert(0, new Suppliers() { SupplierTitle = "Все поставщики" });
            FiltrCmb.ItemsSource = Supp;
            SortCmb.SelectedIndex = FiltrCmb.SelectedIndex = 0;

            UserTxt.Text = Nav.CurrentUser != null ? Nav.CurrentUser.UserFullName : "";
        }


        public void Update()
        {
            var Products = Connection.Context.Products.ToList();
            //Поиск
            if(SerchTxt.Text.Length > 0)
                Products = Products.Where(x => 
                x.Categories.CategoryTitle.ToLower().Contains(SerchTxt.Text.ToLower().Trim()) ||
                x.ProductTitle.ToLower().Contains(SerchTxt.Text.ToLower().Trim()) ||
                x.ProductDescription.ToLower().Contains(SerchTxt.Text.ToLower().Trim()) ||
                x.Manifacturers.ManifacturerTitle.ToLower().Contains(SerchTxt.Text.ToLower().Trim()) ||
                x.Suppliers.SupplierTitle.ToLower().Contains(SerchTxt.Text.ToLower().Trim()) ||
                x.ProductUnit.ToLower().Contains(SerchTxt.Text.ToLower().Trim()) 
                ).ToList();
            //Фильтрация
            if(FiltrCmb.SelectedIndex > 0)
                Products = Products.Where(x=>x.SupplierID == (FiltrCmb.SelectedItem as Suppliers).SupplierID).ToList();
            //Сортировка
            switch (SortCmb.SelectedIndex)
            {
                case 1:
                    Products = Products.OrderBy(x => x.ProductCountInStock).ToList();
                    break;
                case 2:
                    Products = Products.OrderByDescending(x => x.ProductCountInStock).ToList();
                    break;
            }
            ProductsLV.ItemsSource = Products;

        }

        private void FiltrCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)  {Update();}

        private void SortCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)   {Update();}

        private void SerchTxt_TextChanged(object sender, TextChangedEventArgs e){Update();}

        private void AddBtn_Click(object sender, RoutedEventArgs e) {Nav.MainFrame.Navigate(new AddEditProduct(null));}

        private void EditBtn_Click(object sender, RoutedEventArgs e)    {Nav.MainFrame.Navigate(new AddEditProduct((sender as Button).DataContext as Products));}

        private void DelBtn_Click(object sender, RoutedEventArgs e)
        {
            var DelProduct = (sender as Button).DataContext as Products;
            var pathImg = DelProduct.ProductPhoto;
            if(Connection.Context.OrderProducts.Any(x=>x.ProductID == DelProduct.ProductID))
            {
                MessageBox.Show("Невозможно удалить, продукт используется в заказе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                if(MessageBox.Show("Вы действительно хотите удалить товар?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    Connection.Context.Products.Remove(DelProduct);
                    Connection.Context.SaveChanges();
                    Update();
                    if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), pathImg)))
                        File.Delete(Path.Combine(Directory.GetCurrentDirectory(), pathImg));
                }
            }
            catch (Exception ex)    {MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);}
        }

        private void OrderBtn_Click(object sender, RoutedEventArgs e)   {Nav.MainFrame.Navigate(new OrdersPage());}
    }
}
