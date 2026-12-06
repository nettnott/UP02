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

namespace UP02.pages
{
    /// <summary>
    /// Список товаров: поиск, сортировка и фильтр применяются одновременно и в реальном времени.
    /// </summary>
    public partial class ProductsPage : Page
    {
        private List<Products> _all;
        private bool _ascending = true;

        public ProductsPage()
        {
            InitializeComponent();
            _all = Core.Context.Products.ToList();
            // Скрытие лишнего в зависимости от роли
            ToolsPanel.Visibility = Core.CanSearch ? Visibility.Visible : Visibility.Collapsed;
            AddProductButton.Visibility = Core.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            OrdersButton.Visibility = Core.CanOrders ? Visibility.Visible : Visibility.Collapsed;
            ApplyView();
        }

        /// <summary>
        /// Фильтр + поиск + сортировка.
        /// </summary>
        private void ApplyView()
        {
            IEnumerable<Products> view = _all;

            // Поиск по всем текстовым полям сразу
            string q = SearchBox.Text.Trim().ToLower();
            if (q.Length > 0)
                view = view.Where(p =>
                    p.ItemNumber.ToLower().Contains(q) ||
                    p.Name.ToLower().Contains(q) ||
                    p.Description.ToLower().Contains(q) ||
                    p.Categories.Name.ToLower().Contains(q) ||
                    p.Manufacturers.Name.ToLower().Contains(q) ||
                    p.Providers.Name.ToLower().Contains(q) ||
                    p.UnitsOfMeasurement.Name.ToLower().Contains(q));

            // Сортировка по возрастанию/убыванию
            switch (SortCombo.SelectedIndex)
            {
                case 1: view = _ascending ? view.OrderBy(p => p.QuantityInStock) : view.OrderByDescending(p => p.QuantityInStock); break;
                case 2: view = _ascending ? view.OrderBy(p => p.Price) : view.OrderByDescending(p => p.Price); break;
                case 3: view = _ascending ? view.OrderBy(p => p.Discount) : view.OrderByDescending(p => p.Discount); break;
            }

            ProductsList.ItemsSource = view.ToList();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyView();
        }
        private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                ApplyView();
            }
        }
        private void FilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                ApplyView();
            }
        }

        private void DirectionButton_Click(object sender, RoutedEventArgs e)
        {
            _ascending = !_ascending;
            DirectionButton.Content = _ascending ? "По возрастанию" : "По убыванию";
            ApplyView();
        }

        /// <summary>
        /// Клик по строке — редактирование, доступно только администратору.
        /// </summary>
        private void ProductsList_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!Core.IsAdmin)
            {
                return;
            }
            if (ProductsList.SelectedItem is Products p)
            {
                ((MainWindow)Application.Current.MainWindow).ShowProductEdit(p.ID);
            }
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).ShowProductEdit(null);
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).ShowOrders();
        }

        /// <summary>
        /// Возврат к предыдущему действию.
        /// </summary>
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).ShowLogin();
        }
    }
}