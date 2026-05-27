using Microsoft.Win32;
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
    /// Логика взаимодействия для AddEditProduct.xaml
    /// </summary>
    public partial class AddEditProduct : Page
    {
        Products Product;
        string pathToImg, delImage;
        public AddEditProduct(Products Product)
        {
            InitializeComponent();
            Nav.Caption.Text = "Добавить/изменить товар";
            CategoryCmb.ItemsSource = Connection.Context.Categories.ToList();
            ManifactureCmb.ItemsSource = Connection.Context.Manifacturers.ToList();
            SupplierCmb.ItemsSource = Connection.Context.Suppliers.ToList();
            if (Product == null)
            {
                Product = new Products()
                {
                    Categories = Connection.Context.Categories.FirstOrDefault(),
                    Manifacturers = Connection.Context.Manifacturers.FirstOrDefault(),
                    Suppliers = Connection.Context.Suppliers.FirstOrDefault(),
                    ProductArticul = "AAAAAA"
                };
            }
            DataContext = this.Product = Product;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder Errors = new StringBuilder();
            if (string.IsNullOrEmpty(Product.ProductTitle))
                Errors.AppendLine("Название не может быть пустым");
            if (Product.ProductCost < 0)
                Errors.AppendLine("Цена не может быть отрицательной");
            if (Product.ProductDiscount < 0)
                Errors.AppendLine("Скидка не может быть отрицательной");
            if(Errors.Length > 0)
            {
                MessageBox.Show(Errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }    

            if (Product.ProductID == 0)
                Connection.Context.Products.Add(Product);
            try
            {
                Connection.Context.SaveChanges();

                if (File.Exists(pathToImg) && Product.ProductPhoto != null)
                        File.Copy(pathToImg, Path.Combine(Directory.GetCurrentDirectory(),"Images", Product.ProductID + Path.GetExtension(pathToImg)), true);
                if (Product.ProductPhoto == null && File.Exists(delImage))
                    File.Delete(delImage);
                Connection.Context.SaveChanges();
                Nav.MainFrame.GoBack();
            }
            catch (Exception ex)    {MessageBox.Show(ex.Message);}
        }

        private void SelectImgBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Картинки (*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png";
            if (dialog.ShowDialog() == true)
            {
                pathToImg = dialog.FileName;
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = new Uri(pathToImg);
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.EndInit();
                bmp.Freeze();
                if (bmp.PixelHeight <= 200 && bmp.PixelWidth <= 300)
                {
                    ProductImg.Source = bmp;
                    Product.ProductPhoto = $"Images/{Product.ProductID}{Path.GetExtension(pathToImg)}";
                }
                else    {MessageBox.Show("Фото не подходящего размера, ограничение 300x200", "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);}
                    

            }
            
            

        }

        private void DelImgBtn_Click(object sender, RoutedEventArgs e)
        {
            delImage = Path.Combine(Directory.GetCurrentDirectory(),Product.ProductPhoto);
            Product.ProductPhoto = null;
            ProductImg.Source = Product.ProductPhotoImage;
        }
    }
}
