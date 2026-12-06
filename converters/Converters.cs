using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using UP02;

namespace UP02.converters
{
    /// <summary>
    /// true, если число больше параметра (нужно для подсветки скидок).
    /// </summary>
    public class GreaterThanConverter : IValueConverter
    {
        public object Convert(object value, Type t, object parameter, CultureInfo c)
            => System.Convert.ToDouble(value, c) > System.Convert.ToDouble(parameter, c);

        public object ConvertBack(object value, Type t, object parameter, CultureInfo c)
            => throw new NotImplementedException();
    }

    /// <summary>
    /// Итоговая цена с учётом скидки: цена * (100 - скидка) / 100.
    /// </summary>
    public class DiscountedPriceConverter : IValueConverter
    {
        public object Convert(object value, Type t, object parameter, CultureInfo c)
        {
            var p = (Products)value;
            double result = (double)p.Price * (1 - (double)p.Discount / 100);
            return result.ToString("0.00", c) + " ₽";
        }

        public object ConvertBack(object value, Type t, object parameter, CultureInfo c)
            => throw new NotImplementedException();
    }

    /// <summary>
    /// Путь к фото из БД -> картинка; файла нет или путь пуст -> заглушка picture.png.
    /// OnLoad нужен, чтобы файл не блокировался (иначе его нельзя удалить при замене).
    /// </summary>
    public class ImageOrPlaceholderConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string path = value as string;
            System.Diagnostics.Debug.WriteLine($"[ImageConverter] path='{path}'");

            if (!string.IsNullOrEmpty(path))
            {
                string full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
                System.Diagnostics.Debug.WriteLine($"[ImageConverter] full='{full}', exists={File.Exists(full)}");
                if (File.Exists(full)) return LoadBitmap(full);
            }
            return LoadBitmap("pack://application:,,,/Resources/picture.png");
        }

        /// <summary>
        /// Загружает картинку целиком в память и освобождает файл.
        /// </summary>
        private static BitmapImage LoadBitmap(string path)
        {
            var bmp = new BitmapImage();

            // Для pack:// URI (ресурсы проекта)
            if (path.StartsWith("pack://"))
            {
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.UriSource = new Uri(path);
                bmp.EndInit();
            }
            // Для обычных файлов — через StreamSource, чтобы гарантированно прочитать в память
            else
            {
                using (var stream = File.OpenRead(path))
                {
                    bmp.BeginInit();
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.StreamSource = stream;
                    bmp.EndInit();
                }
            }

            bmp.Freeze();
            return bmp;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    /// <summary>
    /// Собирает артикулы товаров заказа в одну строку.
    /// Использует явный join по полям, чтобы не зависеть от навигационных свойств EF.
    /// </summary>
    public class OrderArticlesConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Orders order)
            {
                var articles = (from op in Core.Context.OrderProducts
                                join p in Core.Context.Products on op.ProductID equals p.ID
                                where op.OrderID == order.ID
                                select p.ItemNumber).ToList();
                return string.Join(", ", articles);
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}