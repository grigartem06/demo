using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Obuv2.AppData
{
    public partial class Products
    {
        public SolidColorBrush Background
        {
            get
            {
                string colorString = "#00FFFFFF";
                if(ProductCountInStock == 0)
                    colorString = "#8025FFE6";
                else 
                    if(ProductDiscount > 15)
                    colorString = "#802E8B57";
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorString));
            }
        }

        public decimal ProductCostWithDiscount
        {
            get
            {
                return Math.Round(ProductCost * (1M - ProductDiscount / 100M), 2);
            }
        }

        //public ImageSource ProductPhotoImage => 
        //    new BitmapImage(new Uri(Path.Combine(Directory.GetCurrentDirectory(), ProductPhoto ?? "Images/picture.png")));

        //public ImageSource ProductPhotoImage
        //{
        //    get
        //    {
        //        string path = Path.Combine(Directory.GetCurrentDirectory(), ProductPhoto ?? "Images/picture.png");

        //        byte[] imageData = File.ReadAllBytes(path);
        //        using (MemoryStream stream = new MemoryStream(imageData))
        //        {
        //            BitmapImage bitmap = new BitmapImage();
        //            bitmap.BeginInit();
        //            bitmap.CacheOption = BitmapCacheOption.OnLoad;
        //            bitmap.StreamSource = stream;
        //            bitmap.EndInit();
        //            bitmap.Freeze();
        //            return bitmap;
        //        }
        //    }
        //}

        public ImageSource ProductPhotoImage
        {
            get
            {
                var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ProductPhoto ?? "Images/picture.png");
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = new Uri(path);
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.EndInit();
                bmp.Freeze();
                return bmp;
            }
        }


        public bool CheckUser
        {
            get
            {
                if(Nav.CurrentUser != null)
                    if(Nav.CurrentUser.RoleID == 2)
                        return true;
                return false;
            }
        }
    }
}
