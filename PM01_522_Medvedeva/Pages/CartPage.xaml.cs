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

namespace PM01_522_Medvedeva.Pages
{
    /// <summary>
    /// Логика взаимодействия для CartPage.xaml
    /// </summary>
    public partial class CartPage : Page
    {
        public static List<Products> Cart = new List<Products>();
        public CartPage()
        {
            InitializeComponent();
            LoadCart();
        }

        void LoadCart()
        {
            CartListView.ItemsSource = null;
            CartListView.ItemsSource = Cart;
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            var product = CartListView.SelectedItem as Products;

            if (product == null)
            {
                MessageBox.Show("Выберите товар");
                return;
            }

            Cart.Remove(product);
            LoadCart();
        }

        private void Order_Click(object sender, RoutedEventArgs e)
        {
            if (Cart.Count == 0)
            {
                MessageBox.Show(
                    "Корзина пуста.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(AddressTxt.Text))
            {
                MessageBox.Show(
                    "Введите адрес доставки.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (Core.AppUser == null)
            {
                MessageBox.Show(
                    "Для оформления заказа необходимо войти в систему.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                int newStatusId = 1;
                DateTime now = DateTime.Now;

                foreach (Products product in Cart)
                {
                    decimal priceWithDiscount = product.PriceWithDiscount;
                    decimal lineTotal = priceWithDiscount;

                    Orders order = new Orders
                    {
                        UserId = Core.AppUser.Id,
                        OrderDate = now,
                        DeliveryAddress = AddressTxt.Text.Trim(),
                        StatusId = newStatusId,
                        DeliveryDate = now.AddDays(2),
                        ProductId = product.Id,
                        Quantity = 1,
                        PriceInOrder = priceWithDiscount,
                        LineTotal = lineTotal
                    };

                    Core.Context.Orders.Add(order);
                }

                Core.Context.SaveChanges();

                Cart.Clear();
                LoadCart();

                MessageBox.Show(
                    "Заказ успешно оформлен.",
                    "Информация",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось оформить заказ: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}