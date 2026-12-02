using Lab4Kuh.Model;
using Lab4Kuh.Model.WpfApp.Models;
using Lab4Kuh.Model.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Lab4Kuh
{
    public partial class MainWindow : Window
    {
        private List<Product> _allProducts = new List<Product>();

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var rawData = db.Products
                        .Include(p => p.Category)
                        .Include(p => p.ProductName)
                        .Include(p => p.Manufacturer)
                        .Include(p => p.Supplier)
                        .ToList();

                    _allProducts.Clear();

                    foreach (ProductEntity databaseProduct in rawData)
                    {
                        Product product = new Product();

                        product.Id = databaseProduct.Id;
                        product.CategoryId = databaseProduct.CategoryId;
                        product.ProductNameId = databaseProduct.NameId;
                        product.ManufacturerId = databaseProduct.ManufacturerId;
                        product.SupplierId = databaseProduct.SupplierId;
                        product.Category = GetCategoryName(databaseProduct);
                        product.Article = GetArticle(databaseProduct);
                        product.ProductName = GetProductName(databaseProduct);
                        product.Description = GetDescription(databaseProduct);
                        product.Unit = databaseProduct.Unit ?? "шт.";
                        product.Manufacturer = GetManufacturerName(databaseProduct);
                        product.Supplier = GetSupplierName(databaseProduct);
                        product.Price = (decimal)databaseProduct.Price;
                        product.StockCount = databaseProduct.Count;
                        product.Discount = databaseProduct.Discount;
                        product.ImagePath = databaseProduct.ImagePath ?? "";

                        _allProducts.Add(product);
                    }
                }
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось загрузить товары:\n{ex.Message}",
                    "Ошибка базы данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private string GetCategoryName(ProductEntity product)
        {
            if (product == null || product.Category == null)
            {
                return "";
            }

            return product.Category.Name ?? "";
        }

        private string GetArticle(ProductEntity product)
        {
            if (product == null || product.Article == null)
            {
                return "";
            }

            return product.Article;
        }

        private string GetProductName(ProductEntity product)
        {
            if (product == null || product.ProductName == null)
            {
                return "";
            }

            return product.ProductName.Name ?? "";
        }

        private string GetDescription(ProductEntity product)
        {
            if (product == null || product.Description == null)
            {
                return "";
            }

            return product.Description;
        }

        private string GetManufacturerName(ProductEntity product)
        {
            if (product == null || product.Manufacturer == null)
            {
                return "";
            }

            return product.Manufacturer.Name ?? "";
        }

        private string GetSupplierName(ProductEntity product)
        {
            if (product == null || product.Supplier == null)
            {
                return "";
            }

            return product.Supplier.Name ?? "";
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (SearchBox == null || ProductsList == null)
            {
                return;
            }

            string searchText = SearchBox.Text
                .ToLowerInvariant()
                .Trim();

            string[] words = searchText.Split(
                new[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries);

            List<Product> filteredProducts = new List<Product>();

            foreach (Product product in _allProducts)
            {
                if (words.Length == 0)
                {
                    filteredProducts.Add(product);
                    continue;
                }

                bool allWordsFound = true;

                foreach (string word in words)
                {
                    bool wordFound = false;

                    if (product.ProductName.ToLowerInvariant().Contains(word))
                    {
                        wordFound = true;
                    }
                    else if (product.Category.ToLowerInvariant().Contains(word))
                    {
                        wordFound = true;
                    }
                    else if (product.Article.ToLowerInvariant().Contains(word))
                    {
                        wordFound = true;
                    }
                    else if (product.Description.ToLowerInvariant().Contains(word))
                    {
                        wordFound = true;
                    }
                    else if (product.Manufacturer.ToLowerInvariant().Contains(word))
                    {
                        wordFound = true;
                    }
                    else if (product.Supplier.ToLowerInvariant().Contains(word))
                    {
                        wordFound = true;
                    }

                    if (!wordFound)
                    {
                        allWordsFound = false;
                        break;
                    }
                }

                if (allWordsFound)
                {
                    filteredProducts.Add(product);
                }
            }

            string sort = (SortBox?.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "none";
            filteredProducts = sort switch
            {
                "name" => filteredProducts.OrderBy(p => p.ProductName).ToList(),
                "price" => filteredProducts.OrderBy(p => p.Price).ToList(),
                "count" => filteredProducts.OrderBy(p => p.StockCount).ToList(),
                "discount" => filteredProducts.OrderByDescending(p => p.Discount).ToList(),
                _ => filteredProducts
            };
            ProductsList.ItemsSource = filteredProducts;
            CountText.Text = $"Найдено: {filteredProducts.Count} из {_allProducts.Count}";
        }

        private void ClearSearch_Click(object sender, RoutedEventArgs e) => SearchBox.Clear();

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            int newId;
            try
            {
                using var db = new AppDbContext();
                newId = (db.Products.Select(product => (int?)product.Id).Max() ?? 0) + 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось определить ID нового товара:\n{ex.GetBaseException().Message}", "Ошибка базы данных", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var item = new Product
            {
                Id = newId
            };

            var window = new ProductEditWindow(item, false)
            {
                Owner = this
            };

            if (!window.DataLoaded)
            {
                return;
            }

            if (window.ShowDialog() == true)
            {
                SaveProduct(item, false);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsList.SelectedItem is not Product selected)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            var item = new Product
            {
                Id = selected.Id,
                CategoryId = selected.CategoryId,
                ProductNameId = selected.ProductNameId,
                ManufacturerId = selected.ManufacturerId,
                SupplierId = selected.SupplierId,
                Article = selected.Article,
                Description = selected.Description,
                Price = selected.Price,
                StockCount = selected.StockCount,
                Discount = selected.Discount,
                Unit = selected.Unit,
                ImagePath = selected.ImagePath
            };

            var window = new ProductEditWindow(item, true)
            {
                Owner = this
            };

            if (!window.DataLoaded)
            {
                return;
            }

            if (window.ShowDialog() == true)
            {
                SaveProduct(item, true);
            }
        }

        private void ProductsList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (ProductsList.SelectedItem is Product)
            {
                EditButton_Click(sender, e);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsList.SelectedItem is not Product selected)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            MessageBoxResult answer = MessageBox.Show(
                $"Удалить товар «{selected.ProductName}»?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    var entity = db.Products.Find(selected.Id);

                    if (entity != null)
                    {
                        db.Products.Remove(entity);
                        db.SaveChanges();
                    }
                }

                LoadData();
            }
            catch (Exception ex)
            {
                string errorText = ex.ToString();

                if (errorText.Contains("FK_OrdersArticle_Products"))
                {
                    MessageBox.Show(
                        "Нельзя удалить этот товар: он используется в заказе.\n" +
                        "Сначала удалите товар из заказа или выберите товар, который не используется в заказах.",
                        "Удаление невозможно",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                MessageBox.Show(
                    "Не удалось удалить товар:\n" + ex.GetBaseException().Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void SaveProduct(Product item, bool editing)
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    ProductEntity entity;

                    if (editing)
                    {
                        entity = db.Products.Find(item.Id);

                        if (entity == null)
                        {
                            throw new InvalidOperationException("Товар не найден.");
                        }
                    }
                    else
                    {
                        entity = new ProductEntity
                        {
                            Id = item.Id
                        };

                        db.Products.Add(entity);
                    }

                    entity.Article = item.Article;
                    entity.Description = item.Description;
                    entity.Unit = item.Unit;
                    entity.ImagePath = item.ImagePath;
                    entity.Price = (double)item.Price;
                    entity.Count = item.StockCount;
                    entity.Discount = item.Discount;
                    entity.CategoryId = item.CategoryId;
                    entity.NameId = item.ProductNameId;
                    entity.ManufacturerId = item.ManufacturerId;
                    entity.SupplierId = item.SupplierId;

                    db.SaveChanges();
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось сохранить товар:\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
