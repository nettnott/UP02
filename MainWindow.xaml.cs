using System.Windows;
using UP02;
using UP02.Pages;

namespace UP02
{
    /// <summary>
    /// Главное окно: хедер с ФИО и навигация страниц через Frame.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ShowLogin();
        }

        /// <summary>
        /// Окно входа — первое, что видит пользователь.
        /// </summary>
        public void ShowLogin()
        {
            Core.CurrentUser = null;
            HeaderPanel.Visibility = Visibility.Collapsed;
            Title = "ВелосипедДрайв — Вход";
            MainFrame.Navigate(new LoginPage());
        }

        /// <summary>
        /// Список товаров.
        /// </summary>
        public void ShowProducts()
        {
            UpdateHeader();
            Title = "ВелосипедДрайв — Список товаров";
            MainFrame.Navigate(new ProductsPage());
        }

        /// <summary>
        /// Форма товара: null = добавление, иначе редактирование.
        /// </summary>
        public void ShowProductEdit(int? id)
        {
            UpdateHeader();
            Title = id == null ? "ВелосипедДрайв — Добавление товара" : "ВелосипедДрайв — Редактирование товара";
            MainFrame.Navigate(new ProductEditPage(id));
        }

        /// <summary>
        /// Список заказов.
        /// </summary>
        public void ShowOrders()
        {
            UpdateHeader();
            Title = "ВелосипедДрайв — Список заказов";
            MainFrame.Navigate(new OrdersPage());
        }

        /// <summary>
        /// Форма заказа.
        /// </summary>
        public void ShowOrderEdit(int? id)
        {
            UpdateHeader();
            Title = id == null ? "ВелосипедДрайв — Добавление заказа" : "ВелосипедДрайв — Редактирование заказа";
            MainFrame.Navigate(new OrderEditPage(id));
        }

        /// <summary>
        /// ФИО и роль в правом верхнем углу.
        /// </summary>
        private void UpdateHeader()
        {
            HeaderPanel.Visibility = Visibility.Visible;
            UserFioText.Text = $"{Core.CurrentUser?.FIO} ({Core.RoleName})";
        }

        /// <summary>
        /// Выход на главный экран — окно входа.
        /// </summary>
        private void LogoutButton_Click(object sender, RoutedEventArgs e) => ShowLogin();
    }
}