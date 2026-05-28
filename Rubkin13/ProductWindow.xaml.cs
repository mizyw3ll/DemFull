using Rubkin13.Database;
using Rubkin13.Static;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Rubkin13
{
    public partial class ProductWindow : Window
    {
        private Rubkin13Entities _db = new Rubkin13Entities();
        private string[] _allSort =
        {
            "По умолчанию",
            "Цена по убыванию",
            "Цена по возрастанию",
            "Количество на складе по убыванию",
            "Количество на складе по возрастанию"
        };

        private string[] _allFilter =
        {
            "Все диапазоны",
            "0 - 12.99%",
            "13% - 16.99%",
            "17% и более"
        };

        public ProductWindow()
        {
            InitializeComponent();
            LoadUI();
            LoadData();
            LoadProducts();
        }

        private void LoadUI()
        {
            var role = CurrentSession.CurrentUser?.RoleId;
            var isAdminOrManager = role == 1 || role == 2;

            AdminPanel.Visibility = isAdminOrManager ? Visibility.Visible : Visibility.Collapsed;
            OrderButton.Visibility = isAdminOrManager ? Visibility.Visible : Visibility.Collapsed;
            CreateButton.Visibility = role == 1 ? Visibility.Visible : Visibility.Collapsed;

            var user = CurrentSession.CurrentUser;
            FullNameText.Text = user != null
                ? user.FullName
                : "Гость";
        }

        private void LoadData()
        {
            FilterComboBox.ItemsSource = _allFilter;
            FilterComboBox.SelectedIndex = 0;

            SortComboBox.ItemsSource = _allSort;
            SortComboBox.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            _db = new Rubkin13Entities();
            ProductList.ItemsSource = _db.Product.ToList();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentSession.CurrentUser = null;
            new MainWindow().Show();
            Close();
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            if (new CrudProductWindow().ShowDialog() == true)
                LoadProducts();
        }

        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            new OrderWindow().Show();
            Close();
        }

        private void ApplyFilters()
        {
            var search = SearchBox.Text?.ToLower();
            var filter = FilterComboBox.SelectedIndex;
            var sort = SortComboBox.SelectedIndex;

            var query = _db.Product.Where(p => string.IsNullOrEmpty(search) ||
            new[]
            {
                p.Name,
                p.Article,
                p.Description,
                p.Category.Name,
                p.Supplier.Name,
                p.Producer.Name
            }.Any(t => t.ToLower().Contains(search)));

            switch (filter)
            {
                case 1:
                    query = query.Where(f => f.Discount >= 0 && f.Discount < 13);
                    break;

                case 2:
                    query = query.Where(f => f.Discount >= 13 && f.Discount < 17);
                    break;

                case 3:
                    query = query.Where(f => f.Discount >= 17);
                    break;
            }

            if (sort == 1)
                query = query.OrderByDescending(s => s.Price);

            if (sort == 2)
                query = query.OrderBy(s => s.Price);

            if (sort == 3)
                query = query.OrderByDescending(s => s.AmountInStock);

            if (sort == 4)
                query = query.OrderBy(s => s.AmountInStock);

            ProductList.ItemsSource = query.ToList();

        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();

        }

        private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();

        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (CurrentSession.CurrentUser?.RoleId != 1)
                return;

            if (new CrudProductWindow((int)((Border)sender).Tag).ShowDialog() == true)
            {
                LoadProducts();
            }

        }
    }
}
