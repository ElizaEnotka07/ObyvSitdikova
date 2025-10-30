using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using System.Data.Entity.Validation;

namespace ObyvSitdikova
{
    public partial class AddEditPage : Page
    {
        private Tovar _currentTovar = new Tovar();
        private bool _isNewTovar = true;

        // Конструктор без параметров для создания нового товара
        public AddEditPage()
        {
            InitializeComponent();
            DataContext = _currentTovar;
            _isNewTovar = true;
        }

        // Конструктор с параметром для редактирования существующего товара
        public AddEditPage(Tovar SelectedTovar)
        {
            InitializeComponent();

            if (SelectedTovar != null)
            {
                _currentTovar = SelectedTovar;
                _isNewTovar = false;
            }
            else
            {
                _currentTovar = new Tovar();
                _isNewTovar = true;
            }

            DataContext = _currentTovar;
        }

        private void SaveButton_Click_1(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            // Валидация данных
            if (string.IsNullOrWhiteSpace(_currentTovar.Art))
                errors.AppendLine("Укажите Артикул");
            if (string.IsNullOrWhiteSpace(_currentTovar.ProductName))
                errors.AppendLine("Укажите название");
            if (string.IsNullOrWhiteSpace(_currentTovar.Unit))
                errors.AppendLine("Укажите единицу измерения");
            if (_currentTovar.Cost == 0)
                errors.AppendLine("Укажите цену");
            if (string.IsNullOrWhiteSpace(_currentTovar.Supplier))
                errors.AppendLine("Укажите поставщика");
            if (string.IsNullOrWhiteSpace(_currentTovar.Manufacturer))
                errors.AppendLine("Укажите производителя");
            if (string.IsNullOrWhiteSpace(_currentTovar.ProductCategory))
                errors.AppendLine("Укажите категорию продукта");
            if (_currentTovar.Discount < 0 || _currentTovar.Discount > 100)
                errors.AppendLine("Укажите скидку от 0 до 100");
            if (_currentTovar.QuantityInStock > 240 || _currentTovar.QuantityInStock < 0)
                errors.AppendLine("Укажите количество на складе (0-240)");
            if (string.IsNullOrWhiteSpace(_currentTovar.Description))
                errors.AppendLine("Укажите описание");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                var context = ObyvSitdikovaEntities.GetContext();

                // Убедимся, что все обязательные поля заполнены
                SetDefaultValues();

                if (_isNewTovar)
                {
                    // Для нового товара
                    if (string.IsNullOrWhiteSpace(_currentTovar.Art))
                    {
                        _currentTovar.Art = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
                    }

                    // Проверяем, нет ли уже товара с таким артикулом
                    var existingTovar = context.Tovar.FirstOrDefault(t => t.Art == _currentTovar.Art);
                    if (existingTovar != null)
                    {
                        MessageBox.Show("Товар с таким артикулом уже существует!", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // Добавляем новый товар
                    var newTovar = new Tovar
                    {
                        Art = _currentTovar.Art,
                        ProductName = _currentTovar.ProductName,
                        Unit = _currentTovar.Unit,
                        Cost = _currentTovar.Cost,
                        Supplier = _currentTovar.Supplier,
                        Manufacturer = _currentTovar.Manufacturer,
                        ProductCategory = _currentTovar.ProductCategory,
                        Discount = _currentTovar.Discount,
                        QuantityInStock = _currentTovar.QuantityInStock,
                        Description = _currentTovar.Description,
                        Photo = _currentTovar.Photo // Photo остается string
                    };

                    context.Tovar.Add(newTovar);
                }
                else
                {
                    // Для редактирования существующего товара
                    var existingTovar = context.Tovar.FirstOrDefault(t => t.Art == _currentTovar.Art);
                    if (existingTovar != null)
                    {
                        // Обновляем свойства существующего товара
                        existingTovar.ProductName = _currentTovar.ProductName;
                        existingTovar.Unit = _currentTovar.Unit;
                        existingTovar.Cost = _currentTovar.Cost;
                        existingTovar.Supplier = _currentTovar.Supplier;
                        existingTovar.Manufacturer = _currentTovar.Manufacturer;
                        existingTovar.ProductCategory = _currentTovar.ProductCategory;
                        existingTovar.Discount = _currentTovar.Discount;
                        existingTovar.QuantityInStock = _currentTovar.QuantityInStock;
                        existingTovar.Description = _currentTovar.Description;
                        existingTovar.Photo = _currentTovar.Photo; // Photo остается string
                    }
                    else
                    {
                        MessageBox.Show("Товар не найден в базе данных!", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }

                context.SaveChanges();
                MessageBox.Show("Информация сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                // Возвращаемся назад
                Manager.MainFrame.GoBack();
            }
            catch (DbEntityValidationException ex)
            {
                // Обработка ошибок валидации Entity Framework
                StringBuilder validationErrors = new StringBuilder();
                validationErrors.AppendLine("Ошибки валидации:");

                foreach (var validationResult in ex.EntityValidationErrors)
                {
                    foreach (var error in validationResult.ValidationErrors)
                    {
                        validationErrors.AppendLine($"- {error.PropertyName}: {error.ErrorMessage}");
                    }
                }

                MessageBox.Show(validationErrors.ToString(), "Ошибка валидации",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}\n\nInner: {ex.InnerException?.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.GoBack();
        }

        private void ChangePictureBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog myOpenFileDialog = new OpenFileDialog();
            myOpenFileDialog.Filter = "Image files (*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png|All files (*.*)|*.*";

            if (myOpenFileDialog.ShowDialog() == true)
            {
                try
                {
                    // Сохраняем только путь к файлу как строку
                    _currentTovar.Photo = myOpenFileDialog.FileName;

                    // Обновляем изображение в интерфейсе
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(myOpenFileDialog.FileName);
                    bitmap.EndInit();
                    Photo.Source = bitmap;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке изображения: {ex.Message}",
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Метод для установки значений по умолчанию
        private void SetDefaultValues()
        {
            // Убедимся, что числовые поля имеют значения
            if (_currentTovar.Cost == 0) _currentTovar.Cost = 1;
            if (_currentTovar.Discount < 0) _currentTovar.Discount = 0;
            if (_currentTovar.QuantityInStock < 0) _currentTovar.QuantityInStock = 0;

            // Убедимся, что строковые поля не null
            if (_currentTovar.Art == null) _currentTovar.Art = "";
            if (_currentTovar.ProductName == null) _currentTovar.ProductName = "";
            if (_currentTovar.Unit == null) _currentTovar.Unit = "шт.";
            if (_currentTovar.Supplier == null) _currentTovar.Supplier = "";
            if (_currentTovar.Manufacturer == null) _currentTovar.Manufacturer = "";
            if (_currentTovar.ProductCategory == null) _currentTovar.ProductCategory = "";
            if (_currentTovar.Description == null) _currentTovar.Description = "";
            if (_currentTovar.Photo == null) _currentTovar.Photo = "";
        }
    }
}