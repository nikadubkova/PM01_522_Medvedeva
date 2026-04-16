using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PM01_522_Medvedeva.Pages
{
    public partial class EditAddProductPage : Page
    {
        public Products ChoiceProduct { get; set; }
        public List<ProductType> Categories { get; set; }

        private bool _isNew;
        private string _oldImagePath;

        public EditAddProductPage(Products product)
        {
            InitializeComponent();

            Categories = Core.Context.ProductType.ToList();

            if (product == null)
            {
                ChoiceProduct = new Products();
                _isNew = true;
            }
            else
            {
                ChoiceProduct = product;
                _oldImagePath = product.ImagePath;
                _isNew = false;
            }

            DataContext = ChoiceProduct;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!Check())
                return;

            try
            {
                if (_isNew)
                {
                    Core.Context.Products.Add(ChoiceProduct);
                }

                Core.Context.SaveChanges();

                MessageBox.Show(
                    "Данные сохранены.",
                    "Информация",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка сохранения: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private bool Check()
        {
            if (string.IsNullOrWhiteSpace(ChoiceProduct.Name))
            {
                MessageBox.Show("Введите наименование товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (ChoiceProduct.ProductTypeId <= 0)
            {
                MessageBox.Show("Выберите тип товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (ChoiceProduct.Price < 0)
            {
                MessageBox.Show("Стоимость не может быть отрицательной.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (ChoiceProduct.MinStock < 0 || ChoiceProduct.QuantityInStock < 0)
            {
                MessageBox.Show("Количество и минимальный остаток не могут быть отрицательными.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (ChoiceProduct.DiscountProcent < 0 || ChoiceProduct.DiscountProcent > 100)
            {
                MessageBox.Show("Скидка должна быть в диапазоне от 0 до 100.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Файлы изображений|*.png;*.jpg;*.jpeg";

            if (dlg.ShowDialog() != true)
                return;

            try
            {
                string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                string extension = Path.GetExtension(dlg.FileName);
                string newFileName = Guid.NewGuid() + extension;
                string newPath = Path.Combine(imagesFolder, newFileName);

                File.Copy(dlg.FileName, newPath, true);

                if (!string.IsNullOrWhiteSpace(_oldImagePath) &&
                    File.Exists(_oldImagePath) &&
                    _oldImagePath.Contains(imagesFolder))
                {
                    File.Delete(_oldImagePath);
                }

                ChoiceProduct.ImagePath = newPath;
                _oldImagePath = newPath;

                DataContext = null;
                DataContext = ChoiceProduct;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сохранить изображение: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}