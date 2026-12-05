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

namespace UP02.Pages
{
    /// <summary>
    /// Форма добавления/редактирования заказа (только администратор).
    /// </summary>
    public partial class OrderEditPage : Page
    {
        private readonly Orders _order; // null = новый заказ

        public OrderEditPage(int? orderId)
        {
            InitializeComponent();
            ProductCombo.ItemsSource = Core.Context.Products.OrderBy(p => p.ItemNumber).ToList();
            StatusCombo.ItemsSource = Core.Context.OrderStatuses.ToList();
            PickupCombo.ItemsSource = Core.Context.PickUpPoints.ToList();

            if (orderId == null)
            {
                DeleteButton.Visibility = Visibility.Collapsed;
                OrderDatePicker.SelectedDate = System.DateTime.Today;
                return;
            }

            // П.4.6: при редактировании загружаем данные выбранного заказа
            _order = Core.Context.Orders.Find(orderId.Value);
            if (_order == null)
            {
                MessageBox.Show(
                    "Заказ не найден в базе данных.", 
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                    );
                ((MainWindow)Application.Current.MainWindow).ShowOrders();
                return;
            }

            TitleText.Text = "Редактирование заказа";
            IdText.Text = $"ID заказа: {_order.ID} (только для чтения)";
            IdText.Visibility = Visibility.Visible;

            StatusCombo.SelectedValue = _order.OrderStatusID; // п.4.7: текущий статус виден
            PickupCombo.SelectedValue = _order.PickUpPointID;
            OrderDatePicker.SelectedDate = _order.DateOfOrder;
            IssueDatePicker.SelectedDate = _order.DateOfDelivery;

            // Товар заказа лежит в ProductsOrders, берём первую позицию
            var item = _order.ProductsOrders.FirstOrDefault();
            if (item != null)
            {
                ProductCombo.SelectedValue = item.ProductID;
                QuantityBox.Text = item.Quantity.ToString();
            }
        }

        /// <summary>Проверка ввода и сохранение заказа (п.4.5, 4.8).</summary>
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var errors = new StringBuilder();
            if (ProductCombo.SelectedValue == null)
            {
                errors.AppendLine("• не выбран товар (артикул)");
            }
            if (StatusCombo.SelectedValue == null)
            {
                errors.AppendLine("• не выбран статус заказа");
            }
            if (PickupCombo.SelectedValue == null)
            {
                errors.AppendLine("• не выбран адрес пункта выдачи");
            }
            if (OrderDatePicker.SelectedDate == null)
            {
                errors.AppendLine("• не указана дата заказа");
            }
            if (IssueDatePicker.SelectedDate == null)
            {
                errors.AppendLine("• не указана дата выдачи");
            }
            if (!int.TryParse(QuantityBox.Text.Trim(), out int quantity) || quantity < 1)
            {
                errors.AppendLine("• количество должно быть целым числом от 1");
            }
            if (OrderDatePicker.SelectedDate != null && IssueDatePicker.SelectedDate != null && IssueDatePicker.SelectedDate < OrderDatePicker.SelectedDate)
            {
                errors.AppendLine("• дата выдачи не может быть раньше даты заказа");
            }

            if (errors.Length > 0)
            {
                MessageBox.Show(
                    "Исправьте ошибки в форме:\n" + errors, 
                    "Ошибка ввода",
                    MessageBoxButton.OK, 
                    MessageBoxImage.Error
                    );
                return;
            }

            var order = _order ?? new Orders { Users = Core.CurrentUser }; // заказ привязываем к текущему пользователю
            order.OrderStatusID = (int)StatusCombo.SelectedValue;
            order.PickUpPointID = (int)PickupCombo.SelectedValue;
            order.DateOfOrder = OrderDatePicker.SelectedDate.Value;
            order.DateOfDelivery = IssueDatePicker.SelectedDate.Value;

            if (_order == null)
            {
                Core.Context.Orders.Add(order);
                Core.Context.SaveChanges(); // получаем ID нового заказа
                // Связь товара и заказа через ProductsOrders
                Core.Context.ProductsOrders.Add(new ProductsOrders
                {
                    OrderID = order.ID,
                    ProductID = (int)ProductCombo.SelectedValue,
                    Quantity = quantity
                });
            }
            else
            {
                // Обновляем первую позицию товара в заказе
                var item = order.ProductsOrders.FirstOrDefault();
                if (item != null)
                {
                    item.ProductID = (int)ProductCombo.SelectedValue;
                    item.Quantity = quantity;
                }
            }

            Core.Context.SaveChanges();
            MessageBox.Show(
                "Заказ сохранён в базе данных.", 
                "Информация",
                MessageBoxButton.OK,
                MessageBoxImage.Information
                );
            ((MainWindow)Application.Current.MainWindow).ShowOrders(); // п.4.10: список обновится
        }

        /// <summary>Удаление заказа вместе с его позициями (п.4.9).</summary>
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(
                "Удалить заказ безвозвратно?",
                "Подтверждение удаления",
                 MessageBoxButton.YesNo,
                 MessageBoxImage.Warning
                 ) != MessageBoxResult.Yes)
            { 
                return; 
            }

            var order = Core.Context.Orders.Find(_order.ID);
            // Сначала позиции из связующей таблицы, иначе FK не позволит удалить заказ
            foreach (var item in order.ProductsOrders.ToList())
            {
                Core.Context.ProductsOrders.Remove(item);
            }
            Core.Context.Orders.Remove(order);
            Core.Context.SaveChanges();

            MessageBox.Show(
                "Заказ удалён.", 
                "Информация",
                MessageBoxButton.OK, 
                MessageBoxImage.Information
                );
            ((MainWindow)Application.Current.MainWindow).ShowOrders();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).ShowOrders();
        }
    }
}