using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ObyvSitdikova
{
    public partial class TovarPage : Page
    {
        private User _user;

        public TovarPage(User user)
        {
            InitializeComponent();
            _user = user;

            // Устанавливаем DataContext для привязки
            this.DataContext = this;

            ComboType.SelectedIndex = 0;
            // Получаем текущие товары
            var currentProducts = ObyvSitdikovaEntities.GetContext().Tovar.ToList();
            TovarPageList.ItemsSource = currentProducts;

            // Устанавливаем текст для отображения информации о пользователе
            if (user != null)
            {
                string logi = $"{user.FirstName} {user.Name} {user.LastName}";
                Imya.Text = logi;

                switch (user.RoleID)
                {
                    case 1: Role.Text = "Администратор"; break;
                    case 2: Role.Text = "Менеджер"; break;
                    case 3: Role.Text = "Авторизированный клиент"; break;
                    default: Role.Text = "Гость"; break;
                }
            }
            else
            {
                Role.Text = "Гость";
            }

            // Управляем видимостью элементов поиска и фильтрации
            UpdateSearchControlsVisibility();

            Update();
        }

        // Свойство для привязки в XAML
        public User CurrentUser => _user;

        private void UpdateSearchControlsVisibility()
        {
            if (_user == null)
            {
                // Скрываем все элементы управления для неавторизованных пользователей
                TBoxSearch.Visibility = Visibility.Collapsed;
                TBoxSearch2.Visibility = Visibility.Collapsed;
                RButtonUp.Visibility = Visibility.Collapsed;
                RButtonDown.Visibility = Visibility.Collapsed;
                ComboType.Visibility = Visibility.Collapsed;

                // Скрываем текстовые надписи
                TextSearchLabel.Visibility = Visibility.Collapsed;
                TextSupplierLabel.Visibility = Visibility.Collapsed;
                return;
            }

            // Управляем видимостью в зависимости от роли
            switch (_user.RoleID)
            {
                case 1: // Администратор - все элементы видны
                case 2: // Менеджер - все элементы видны
                    TBoxSearch.Visibility = Visibility.Visible;
                    TBoxSearch2.Visibility = Visibility.Visible;
                    RButtonUp.Visibility = Visibility.Visible;
                    RButtonDown.Visibility = Visibility.Visible;
                    ComboType.Visibility = Visibility.Visible;

                    // Показываем текстовые надписи
                    TextSearchLabel.Visibility = Visibility.Visible;
                    TextSupplierLabel.Visibility = Visibility.Visible;
                    break;
                default: // Все остальные - элементы скрыты
                    TBoxSearch.Visibility = Visibility.Collapsed;
                    TBoxSearch2.Visibility = Visibility.Collapsed;
                    RButtonUp.Visibility = Visibility.Collapsed;
                    RButtonDown.Visibility = Visibility.Collapsed;
                    ComboType.Visibility = Visibility.Collapsed;

                    // Скрываем текстовые надписи
                    TextSearchLabel.Visibility = Visibility.Collapsed;
                    TextSupplierLabel.Visibility = Visibility.Collapsed;
                    break;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Переход на страницу добавления/редактирования товара
            if (_user.RoleID == 1) // Только администратор может добавлять/редактировать
            {
                Manager.MainFrame.Navigate(new AddEditPage());
            }
        }

        private void TBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            Update();
        }

        private void RButtonUp_Checked(object sender, RoutedEventArgs e)
        {
            Update();
        }

        private void RButtonDown_Checked(object sender, RoutedEventArgs e)
        {
            Update();
        }

        private void Update()
        {
            var currentTovar = ObyvSitdikovaEntities.GetContext().Tovar.ToList();

            if (_user != null)
            {
                // Фильтрация по имени товара только для менеджеров и администраторов
                if (_user.RoleID == 1 || _user.RoleID == 2)
                {
                    string searchText = TBoxSearch.Text.ToLower();
                    string searchText2 = TBoxSearch2.Text.ToLower();

                    if (!string.IsNullOrEmpty(searchText) || !string.IsNullOrEmpty(searchText2))
                    {
                        currentTovar = currentTovar.Where(p =>
                            // Условия для первого поиска (если есть текст)            
                            (string.IsNullOrEmpty(searchText) ||
                             p.ProductName.ToLower().Contains(searchText) ||
                             p.ProductCategory.ToLower().Contains(searchText) ||
                             p.Description.ToLower().Contains(searchText) ||
                             p.Manufacturer.ToLower().Contains(searchText) ||
                             p.Supplier.ToLower().Contains(searchText))
                            &&
                            // Условия для второго поиска (если есть текст)            
                            (string.IsNullOrEmpty(searchText2) ||
                             p.ProductName.ToLower().Contains(searchText2) ||
                             p.ProductCategory.ToLower().Contains(searchText2) ||
                             p.Description.ToLower().Contains(searchText2) ||
                             p.Manufacturer.ToLower().Contains(searchText2) ||
                             p.Supplier.ToLower().Contains(searchText2))
                        ).ToList();
                    }
                }

                // Фильтрация по типу
                if (ComboType.SelectedIndex == 1)
                {
                    currentTovar = currentTovar.Where(p => p.Supplier.Contains("Kari")).ToList();
                }
                if (ComboType.SelectedIndex == 2)
                {
                    currentTovar = currentTovar.Where(p => p.Supplier.Contains("Обувь для вас")).ToList();
                }

                // Сортировка
                if (RButtonDown.IsChecked == true)
                {
                    currentTovar = currentTovar.OrderByDescending(p => p.QuantityInStock).ToList();
                }
                if (RButtonUp.IsChecked == true)
                {
                    currentTovar = currentTovar.OrderBy(p => p.QuantityInStock).ToList();
                }

                TovarPageList.ItemsSource = currentTovar;
            }
        }

        private void ComboType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Update();
        }

        private void TovarPageList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Update();
        }

        private void TBoxSearch2_TextChanged(object sender, TextChangedEventArgs e)
        {
            Update();
        }

        private void edit_Click(object sender, RoutedEventArgs e)
        {
            // Редактирование может выполнять администратор и менеджер
            if (_user.RoleID == 1 || _user.RoleID == 2)
            {
                // Получаем выбранный товар
                var selectedTovar = TovarPageList.SelectedItem as Tovar;
                if (selectedTovar != null)
                {
                    // Переход на страницу редактирования товара
                    Manager.MainFrame.Navigate(new AddEditPage(selectedTovar));
                }
                else
                {
                    MessageBox.Show("Пожалуйста, выберите товар для редактирования", "Внимание",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("У вас нет прав для редактирования товаров", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void delete_Click(object sender, RoutedEventArgs e)
        {
            // Удаление может выполнять только администратор
            if (_user.RoleID == 1)
            {
                var selectedTovar = TovarPageList.SelectedItem as Tovar;
                if (selectedTovar != null)
                {
                    var result = MessageBox.Show($"Вы уверены, что хотите удалить товар '{selectedTovar.ProductName}'?",
                                               "Подтверждение удаления",
                                               MessageBoxButton.YesNo,
                                               MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        try
                        {
                            var context = ObyvSitdikovaEntities.GetContext();
                            context.Tovar.Remove(selectedTovar);
                            context.SaveChanges();
                            Update(); // Обновляем список
                            MessageBox.Show("Товар успешно удален", "Успех",
                                          MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка при удалении товара: {ex.Message}", "Ошибка",
                                          MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Пожалуйста, выберите товар для удаления", "Внимание",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("У вас нет прав для удаления товаров", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void addButton_Click(object sender, RoutedEventArgs e)
        {
            // Добавление может выполнять только администратор
            if (_user.RoleID == 1)
            {
                // Переход на страницу добавления нового товара
                Manager.MainFrame.Navigate(new AddEditPage(null)); // null означает создание нового товара
            }
            else
            {
                MessageBox.Show("У вас нет прав для добавления товаров", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void editButton_Click(object sender, RoutedEventArgs e)
        {
            // Альтернативная кнопка редактирования - та же логика
            edit_Click(sender, e);
        }

        private void deleteButton_Click(object sender, RoutedEventArgs e)
        {
            // Альтернативная кнопка удаления - та же логика
            delete_Click(sender, e);
        }
    }
}