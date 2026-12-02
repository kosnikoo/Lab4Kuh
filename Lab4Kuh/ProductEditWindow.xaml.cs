using Lab4Kuh.Model;
using Lab4Kuh.Model.Entities;
using Lab4Kuh.Model.WpfApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Windows;

namespace Lab4Kuh
{
    public partial class ProductEditWindow : Window
    {
        private readonly Product _product;
        public bool DataLoaded { get; private set; }

        public ProductEditWindow(Product product, bool editing)
        {
            InitializeComponent();
            _product = product;
            if (editing)
            {
                Title = "Редактирование товара";
                IdPanel.Visibility = Visibility.Visible;
                IdBox.Text = product.Id.ToString();
            }
            else
            {
                Title = "Добавление товара";
            }

            if (!LoadReferenceData())
            {
                return;
            }

            DataLoaded = true;

            ArticleBox.Text = product.Article ?? "";
            DescriptionBox.Text = product.Description ?? "";
            UnitBox.Text = product.Unit ?? "шт.";
            PriceBox.Text = product.Price.ToString();
            CountBox.Text = product.StockCount.ToString();
            DiscountBox.Text = product.Discount.ToString();
            if (editing)
            {
                SelectCategory(product.CategoryId);
                SelectProductName(product.ProductNameId);
                SelectManufacturer(product.ManufacturerId);
                SelectSupplier(product.SupplierId);
            }
        }

        private bool LoadReferenceData()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    List<Category> categories = db.Categories
                        .Select(x => new Category
                        {
                            Id = x.Id,
                            Name = x.Name ?? ""
                        })
                        .ToList();

                    List<ProductName> productNames = db.ProductNames
                        .Select(x => new ProductName
                        {
                            Id = x.Id,
                            Name = x.Name ?? ""
                        })
                        .ToList();

                    List<Manufacturer> manufacturers = db.Manufacturers
                        .Select(x => new Manufacturer
                        {
                            Id = x.Id,
                            Name = x.Name ?? ""
                        })
                        .ToList();

                    List<Supplier> suppliers = db.Suppliers
                        .Select(x => new Supplier
                        {
                            Id = x.Id,
                            Name = x.Name ?? ""
                        })
                        .ToList();

                    if (categories.Count == 0 || productNames.Count == 0 ||
                        manufacturers.Count == 0 || suppliers.Count == 0)
                    {
                        MessageBox.Show(
                            "Данные для товара не загружены: один из справочников пуст.\n" +
                            "Проверьте таблицы Categories, ProductNames, Manufacturers и Suppliers в базе BDlab4.",
                            "Нет данных",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return false;
                    }

                    CategoryBox.ItemsSource = categories;
                    NameBox.ItemsSource = productNames;
                    ManufacturerBox.ItemsSource = manufacturers;
                    SupplierBox.ItemsSource = suppliers;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить данные для товара:\n" +
                    ex.GetBaseException().Message,
                    "Ошибка базы данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return false;
            }
        }

        private void SelectCategory(int id)
        {
            foreach (Category item in CategoryBox.Items)
            {
                if (item.Id == id)
                {
                    CategoryBox.SelectedItem = item;
                    return;
                }
            }
        }

        private void SelectProductName(int id)
        {
            foreach (ProductName item in NameBox.Items)
            {
                if (item.Id == id)
                {
                    NameBox.SelectedItem = item;
                    return;
                }
            }
        }

        private void SelectManufacturer(int id)
        {
            foreach (Manufacturer item in ManufacturerBox.Items)
            {
                if (item.Id == id)
                {
                    ManufacturerBox.SelectedItem = item;
                    return;
                }
            }
        }

        private void SelectSupplier(int id)
        {
            foreach (Supplier item in SupplierBox.Items)
            {
                if (item.Id == id)
                {
                    SupplierBox.SelectedItem = item;
                    return;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ArticleBox.Text) || ArticleBox.Text.Length > 255)
            {
                MessageBox.Show(
                    "Укажите артикул (не более 255 символов).",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (NameBox.Items.Count == 0 || CategoryBox.Items.Count == 0 ||
                ManufacturerBox.Items.Count == 0 || SupplierBox.Items.Count == 0)
            {
                MessageBox.Show(
                    "Данные для сохранения отсутствуют. Закройте окно и проверьте подключение к базе BDlab4.",
                    "Нет данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (NameBox.SelectedItem == null || CategoryBox.SelectedItem == null ||
                ManufacturerBox.SelectedItem == null || SupplierBox.SelectedItem == null)
            {
                MessageBox.Show(
                    "В справочниках не хватает данных. Проверьте, что в базе есть название товара, категория, производитель и поставщик.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            ProductName selectedName = (ProductName)NameBox.SelectedItem;
            Category selectedCategory = (Category)CategoryBox.SelectedItem;
            Manufacturer selectedManufacturer = (Manufacturer)ManufacturerBox.SelectedItem;
            Supplier selectedSupplier = (Supplier)SupplierBox.SelectedItem;

            int nameId = selectedName.Id;
            int categoryId = selectedCategory.Id;
            int manufacturerId = selectedManufacturer.Id;
            int supplierId = selectedSupplier.Id;

            double price;
            double count;
            double discount;

            bool priceIsNumber = TryNumber(PriceBox.Text, out price);
            bool countIsNumber = TryNumber(CountBox.Text, out count);
            bool discountIsNumber = TryNumber(DiscountBox.Text, out discount);

            if (!priceIsNumber || price < 0 ||
                !countIsNumber || count < 0 ||
                !discountIsNumber || discount < 0 || discount > 100)
            {
                MessageBox.Show(
                    "Цена и количество должны быть неотрицательными числами, скидка — от 0 до 100.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (DescriptionBox.Text.Length > 255)
            {
                MessageBox.Show("Описание не должно превышать 255 символов.");
                return;
            }

            _product.Article = ArticleBox.Text.Trim();
            _product.Description = DescriptionBox.Text.Trim();
            _product.Unit = string.IsNullOrWhiteSpace(UnitBox.Text) ? "шт." : UnitBox.Text.Trim();
            _product.Price = (decimal)price;
            _product.StockCount = count;
            _product.Discount = discount;
            _product.ProductNameId = nameId;
            _product.CategoryId = categoryId;
            _product.ManufacturerId = manufacturerId;
            _product.SupplierId = supplierId;
            DialogResult = true;
        }

        private static bool TryNumber(string text, out double value)
        {
            return double.TryParse(text, out value);
        }
    }
}
