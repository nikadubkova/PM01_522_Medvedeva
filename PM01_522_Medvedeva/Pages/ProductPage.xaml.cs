using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace PM01_522_Medvedeva.Pages
{
    public partial class ProductPage : Page
    {
        private List<Products> _products = new List<Products>();

        public ProductPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _products = Core.Context.Products
                    .Include("ProductType")
                    .ToList();

                ProductListBox.ItemsSource = _products;

                var productTypes = Core.Context.ProductType
                    .Select(t => t.Name)
                    .ToList();

                productTypes.Insert(0, "Все типы продукции");

                FiltrCmbBx.ItemsSource = productTypes;

                if (FiltrCmbBx.SelectedIndex == -1)
                    FiltrCmbBx.SelectedIndex = 0;

                ApplyRole();
                ApplyFilters();
            }
            catch (EntityException)
            {
                MessageBox.Show(
                    "Не удалось загрузить товары. Проверьте подключение к базе данных.",
                    "Ошибка загрузки",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при загрузке товаров: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ApplyRole()
        {
            int? role = Core.AppUser?.RoleId;

            bool isAdmin = role == 3;
            bool isManager = role == 2;
            bool isUser = role == 1;
            bool isGuest = role == null;

            AuthBtn.Visibility = isGuest ? Visibility.Visible : Visibility.Collapsed;
            CartBtn.Visibility = isGuest ? Visibility.Collapsed : Visibility.Visible;
            OrdersBtn.Visibility = (isAdmin || isManager) ? Visibility.Visible : Visibility.Collapsed;

            if (isAdmin)
            {
                AdminStPanl.Visibility = Visibility.Visible;
                DeleteBtn.Visibility = Visibility.Visible;
            }
            else if (isManager)
            {
                AdminStPanl.Visibility = Visibility.Visible;
                DeleteBtn.Visibility = Visibility.Collapsed;
            }
            else
            {
                AdminStPanl.Visibility = Visibility.Collapsed;
            }
        }

        private void Update(object sender, EventArgs e)
        {
            if (!IsLoaded)
                return;

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_products == null || SearchTxtBx == null || SortCmbBx == null || FiltrCmbBx == null || ProductListBox == null)
                return;

            IEnumerable<Products> result = _products;

            string searchText = SearchTxtBx.Text?.Trim().ToLower() ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                result = result.Where(p =>
                    (p.Name ?? "").ToLower().Contains(searchText) ||
                    (p.Description ?? "").ToLower().Contains(searchText) ||
                    (p.Composition ?? "").ToLower().Contains(searchText) ||
                    (p.ProductType?.Name ?? "").ToLower().Contains(searchText));
            }

            string selectedType = FiltrCmbBx.SelectedItem as string;

            if (!string.IsNullOrWhiteSpace(selectedType) &&
                selectedType != "Все типы продукции")
            {
                result = result.Where(p => p.ProductType != null && p.ProductType.Name == selectedType);
            }

            switch (SortCmbBx.SelectedIndex)
            {
                case 1:
                    result = result.OrderBy(p => p.Price);
                    break;
                case 2:
                    result = result.OrderByDescending(p => p.Price);
                    break;
            }

            ProductListBox.ItemsSource = result.ToList();
        }

        private void AuthBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (Core.AppUser == null)
            {
                MessageBox.Show(
                    "Чтобы добавить товар в корзину, сначала войдите в систему.",
                    "Доступ ограничен",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            Products product = (sender as Button)?.Tag as Products;
            if (product == null)
                return;

            CartPage.Cart.Add(product);

            MessageBox.Show(
                "Товар добавлен в корзину.",
                "Информация",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditAddProductPage(null));
        }

        private void RedProduct_Click(object sender, RoutedEventArgs e)
        {
            Products product = ProductListBox.SelectedItem as Products;

            if (product == null)
            {
                MessageBox.Show(
                    "Сначала выберите товар.",
                    "Предупреждение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            NavigationService.Navigate(new EditAddProductPage(product));
        }

        private void ProductListBox_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (Core.AppUser == null)
                return;

            Products product = ProductListBox.SelectedItem as Products;
            if (product != null)
            {
                NavigationService.Navigate(new EditAddProductPage(product));
            }
        }

        private void Cart_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CartPage());
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            if (Core.AppUser == null || (Core.AppUser.RoleId != 2 && Core.AppUser.RoleId != 3))
            {
                MessageBox.Show(
                    "У вас нет доступа к заказам.",
                    "Доступ запрещен",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            NavigationService.Navigate(new OrdersPage());
        }

        private void DelProduct_Click(object sender, RoutedEventArgs e)
        {
            Products product = ProductListBox.SelectedItem as Products;

            if (product == null)
            {
                MessageBox.Show(
                    "Сначала выберите товар.",
                    "Предупреждение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show(
                "Удалить выбранный товар?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    Core.Context.Products.Remove(product);
                    Core.Context.SaveChanges();
                    LoadData();

                    MessageBox.Show(
                        "Товар удалён.",
                        "Информация",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Не удалось удалить товар: " + ex.Message,
                        "Ошибка удаления",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }
    }
}