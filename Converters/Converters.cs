using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using UP02;

namespace UP02.Converters
{
    /// <summary>true, если число больше параметра (нужно для подсветки скидок).</summary>
    public class GreaterThanConverter : IValueConverter
    {
        public object Convert(object value, Type t, object parameter, CultureInfo c)
            => System.Convert.ToDouble(value, c) > System.Convert.ToDouble(parameter, c);

        public object ConvertBack(object value, Type t, object parameter, CultureInfo c)
            => throw new NotImplementedException();
    }

    /// <summary>Итоговая цена с учётом скидки: цена * (100 - скидка) / 100.</summary>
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

    /// <summary>Путь к фото из БД -> картинка; если файла нет или путь пуст -> заглушка picture.png.</summary>
    public class ImageOrPlaceholderConverter : IValueConverter
    {
        public object Convert(object value, Type t, object parameter, CultureInfo c)
        {
            string path = value as string;
            if (!string.IsNullOrEmpty(path))
            {
                string full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
                if (File.Exists(full))
                    return new BitmapImage(new Uri(full));
            }
            return new BitmapImage(new Uri("pack://application:,,,/Resources/picture.png"));
        }

        public object ConvertBack(object value, Type t, object parameter, CultureInfo c)
            => throw new NotImplementedException();
    }

    /// <summary>Собирает артикулы товаров заказа в одну строку (через ProductsOrders).</summary>
    public class OrderArticlesConverter : IValueConverter
    {
        public object Convert(object value, Type t, object parameter, CultureInfo c)
        {
            var order = (Orders)value;
            return string.Join(", ", order.ProductsOrders.Select(po => po.Products.ItemNumber));
        }

        public object ConvertBack(object value, Type t, object parameter, CultureInfo c)
            => throw new NotImplementedException();
    }
}